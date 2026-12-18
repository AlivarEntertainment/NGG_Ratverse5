using UnityEngine;
using Mirror;
using System.Collections;
public class WolfAI : NetworkBehaviour
{
    // ══════════════════════════════════════════════
    //  SYNCVAR
    // ══════════════════════════════════════════════
    [SyncVar(hook = nameof(OnSyncAngryChanged))] private bool  syncIsAngry;
    [SyncVar(hook = nameof(OnSyncChillChanged))] private bool  syncIsChill;
    [SyncVar] private float syncFacing = 1f;

    // ══════════════════════════════════════════════
    //  НАСТРОЙКИ
    // ══════════════════════════════════════════════
    [Header("Зона патрулирования (мировые координаты)")]
    public Vector2 zoneBottomLeft = new Vector2(-5f, -5f);
    public Vector2 zoneTopRight  = new Vector2( 5f,  5f);

    [Header("Скорости")]
    public float moveSpeed  = 3f;
    public float chaseSpeed = 5.5f;

    [Header("Обнаружение / Поимка")]
    public float detectionRadius        = 5f;
    public float catchRadius            = 0.4f;   // радиус у носа (frontPoint)
    public float catchBodyRadius        = 0.7f;   // радиус у тела волка
    public float catchDistanceThreshold = 0.8f;   // прямое расстояние волк↔игрок
    public LayerMask playerLayer;

    [Header("Ссылки")]
    public Transform frontPoint;
    public Transform neckPivot;

    [Header("Шея (визуал)")]
    public float headRotationSpeed     = 12f;
    public float maxHeadAngle          = 60f;
    public float neckVelocityDeadzone  = 0.4f;
    public float neckVelocitySmoothing = 18f;

    [Header("Кулдаун атаки")]
    public float attackCooldown = 10f;

    [Header("Паузы патруля")]
    public float pauseTimeMin = 1f;
    public float pauseTimeMax = 3f;

    [Header("Препятствия (использует brain-клиент)")]
    public LayerMask obstacleLayer;
    public float pathCheckInterval = 0.4f;
    public int   maxTargetAttempts = 20;

    [Header("Столкновения со стенками")]
    public float wallCollisionRadius = 0.6f;
    public LayerMask wallLayer;

    // ══════════════════════════════════════════════
    //  BRAIN STATE (клиент-мозг)
    // ══════════════════════════════════════════════
    private bool    isBrain;
    private bool    brainStarted;
    private Vector2 brainTarget;
    private float   brainSpeed;
    private bool    brainPaused;
    private float   brainPauseTimer;
    private bool    brainChasing;
    private NetworkIdentity brainPlayer;
    private float   brainPathCheckTimer;
    private float   brainFacing = 1f;
    private float   brainSendTimer;
    private double  brainCooldownUntil;

    private const float SendInterval = 1f / 15f;

    // ══════════════════════════════════════════════
    //  SERVER STATE
    // ══════════════════════════════════════════════
    private int     srvBrainConnId = -1;
    private bool    srvHasCommand;
    private Vector2 srvTarget;
    private float   srvSpeed;
    private double  srvCooldownUntil;

    // ══════════════════════════════════════════════
    //  VISUAL STATE
    // ══════════════════════════════════════════════
    private Animator animator;
    private Vector2  lastClientPos;
    private Vector2  smoothedVelocity;
    private bool     visualInit;
    private float    currentNeckAngle;
    private float    targetNeckAngle;

    // ══════════════════════════════════════════════
    //  LIFECYCLE
    // ══════════════════════════════════════════════
    private void Awake() { animator = GetComponent<Animator>(); }





public Vector2 knockbackForce;
public float knockbackDecay = 0f;



    private void Update()
    {
        if (isServer) ServerTick();
        if (isBrain)  BrainTick();

        if (knockbackDecay > 0.1f) {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(brainTarget.x + (3 * transform.localScale.x), brainTarget.y - 0.5f), 100);
            Debug.Log("DEEEEEECCCAAAAY");
            knockbackDecay = 0;
        }
    }

    private void LateUpdate()
    {
        if (isClient) ClientVisualTick();
    }

    // ══════════════════════════════════════════════
    //  SERVER
    // ══════════════════════════════════════════════
    private void ServerTick()
    {
        ServerEnsureBrain();

        if (srvHasCommand && srvSpeed > 0.01f)
        {
            Vector2 currentPosition = transform.position;

            Vector2 nextPosition = Vector2.MoveTowards(
                currentPosition,
                srvTarget,
                srvSpeed * Time.deltaTime
            );

            transform.position = GetSafePosition(
                currentPosition,
                nextPosition
            );
        }

        ServerCatchCheck();
    }

    private void ServerEnsureBrain()
    {
        int desired = -1;

        foreach (var kv in NetworkServer.connections)
        {
            if (kv.Key == 0) continue;
            if (!kv.Value.isReady) continue;
            desired = kv.Key;
            break;
        }

        if (desired < 0 && NetworkServer.localConnection != null)
            desired = NetworkServer.localConnection.connectionId;

        if (desired == srvBrainConnId) return;

        if (srvBrainConnId >= 0)
        {
            if (srvBrainConnId == 0)
            {
                isBrain = false;
            }
            else if (NetworkServer.connections.TryGetValue(srvBrainConnId, out var oldConn))
            {
                TargetRpcLoseBrain(oldConn);
            }
        }

        srvBrainConnId = desired;
        srvHasCommand  = false;

        if (desired < 0)
        {
            Debug.Log("[SERVER] 🧠 Нет кандидата на brain.");
            return;
        }

        if (desired == 0)
        {
            isBrain      = true;
            brainStarted = false;
            Debug.Log("[SERVER] 🧠 Brain = хост (нет клиентов).");
        }
        else if (NetworkServer.connections.TryGetValue(desired, out var newConn))
        {
            TargetRpcBecomeBrain(newConn);
            Debug.Log($"[SERVER] 🧠 Brain = connId {desired}.");
        }
    }

    [TargetRpc]
    private void TargetRpcBecomeBrain(NetworkConnection target)
    {
        if (isBrain) return;
        isBrain      = true;
        brainStarted = false;
        Debug.Log($"[CLIENT] 🧠 Становлюсь мозгом волка #{netId}.");
    }

    [TargetRpc]
    private void TargetRpcLoseBrain(NetworkConnection target)
    {
        isBrain = false;
        Debug.Log($"[CLIENT] 🧠 Перестаю быть мозгом волка #{netId}.");
    }

    // ── ПОИМКА ──────────────────────────────────
    private void ServerCatchCheck()
    {
        if (!syncIsAngry) return;
        if (NetworkTime.time < srvCooldownUntil) return;

        // 1) Касание носом
        if (frontPoint != null && TryCatchAt(frontPoint.position, catchRadius)) return;

        // 2) Касание телом
        if (TryCatchAt(transform.position, catchBodyRadius)) return;

        // 3) Прямое расстояние до ближайшего игрока в радиусе обнаружения
        var hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, playerLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            var nid = TryGetPlayer(hits[i]);
            if (nid == null) continue;

            float d = Vector2.Distance(transform.position, hits[i].transform.position);
            if (d <= catchDistanceThreshold)
            {   
                transform.position = Vector2.MoveTowards(transform.position, new Vector2(brainTarget.x + (1 * transform.localScale.x), brainTarget.y - 1), 100);
               knockbackDecay = 3;
               
                ServerOnCaught(nid.netId);
                
                Debug.Log("БРОБРОГУГУГУ");
                return;
            }
        }
    }

    private bool TryCatchAt(Vector2 point, float radius)
    {
        var hits = Physics2D.OverlapCircleAll(point, radius, playerLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            var nid = TryGetPlayer(hits[i]);
            if (nid != null) { ServerOnCaught(nid.netId); 
                 knockbackDecay = 3;
               
                Debug.Log(brainTarget.x + brainTarget.y ); return true; 
            
            }
        }
        return false;
    }

    private NetworkIdentity TryGetPlayer(Collider2D c)
    {
        if (c == null) return null;
        if (!c.CompareTag("Player")) return null;
        return c.GetComponentInParent<NetworkIdentity>();
    }

    [Server]
    private void ServerOnCaught(uint caughtNetId)
    {
        srvCooldownUntil = NetworkTime.time + attackCooldown;
        syncIsAngry      = false;
        syncIsChill      = true;
        Debug.Log("БРОБРОГУГУГУ111111");
         knockbackDecay = 3;
        Debug.Log(brainTarget.x + " 4 " + brainTarget.y);
        RpcPlayerCaught(caughtNetId);

        if (NetworkServer.connections.TryGetValue(srvBrainConnId, out var brainConn))
            TargetRpcOnCaught(brainConn);
    }

    [ClientRpc]
    private void RpcPlayerCaught(uint playerNetId)
    {   
         knockbackDecay = 3;
        if (animator != null) 
        {   
            knockbackDecay = 3;

            Debug.Log(brainTarget.x + " 3 " + brainTarget.y);
            PlayerMovement playerMovement = brainPlayer.gameObject.GetComponent<PlayerMovement>();
            StartCoroutine(StopPlayer(playerMovement));
            animator.SetTrigger("Kick"); 
            Debug.Log("БРОБРОГУГУГУ2222222");
            
        }
    }

    IEnumerator StopPlayer(PlayerMovement player)
    {   
        this.gameObject.transform.position = Vector2.MoveTowards(transform.position, new Vector2(brainTarget.x + (1 * transform.localScale.x), brainTarget.y - 1), 15 * Time.deltaTime);
               
        float Speed = player.moveSpeed;
        player.moveSpeed = 0.1f;
        yield return new WaitForSeconds(4);
        player.moveSpeed = Speed;
    }













    [TargetRpc]
    private void TargetRpcOnCaught(NetworkConnection target)
    {
        brainChasing       = false;
        brainPlayer        = null;
        brainPaused        = true;
        brainPauseTimer    = attackCooldown;
        brainCooldownUntil = NetworkTime.time + attackCooldown;
    }

    // ── COMMAND ─────────────────────────────────
    [Command(requiresAuthority = false)]
    private void CmdReportBrainState(Vector2 target, float speed,
                                     bool chasing, bool paused, float facing,
                                     NetworkConnectionToClient sender = null)
    {
        if (sender == null) return;
        if (sender.connectionId != srvBrainConnId) return;

        srvHasCommand = true;
        srvTarget     = target;
        srvSpeed      = speed;

        syncIsAngry = chasing;
        syncIsChill = paused;
        syncFacing  = facing >= 0f ? 1f : -1f;
    }

    // ══════════════════════════════════════════════
    //  BRAIN (клиент)
    // ══════════════════════════════════════════════
    private void BrainTick()
    {
        if (!brainStarted)
        {
            brainStarted = true;
            BrainPickNewTarget();
            Debug.Log("[BRAIN] Старт.");
        }

        BrainDetectPlayer();

        if (brainChasing && brainPlayer != null)
        {
            brainTarget = brainPlayer.transform.position;
            brainSpeed  = chaseSpeed;
            brainPaused = false;
        }
        else if (brainPaused)
        {
            brainPauseTimer -= Time.deltaTime;
            brainSpeed = 0f;
            if (brainPauseTimer <= 0f)
            {
                brainPaused = false;
                BrainPickNewTarget();
            }
        }
        else
        {
            brainSpeed = moveSpeed;

            float d = Vector2.Distance(transform.position, brainTarget);
            if (d < 0.15f)
            {
                brainPaused     = true;
                brainPauseTimer = Random.Range(pauseTimeMin, pauseTimeMax);
            }
            else if (BrainIsWallAhead())
            {
                BrainPickNewTarget();
            }
            else
            {
                brainPathCheckTimer -= Time.deltaTime;
                if (brainPathCheckTimer <= 0f)
                {
                    brainPathCheckTimer = pathCheckInterval;
                    if (!BrainIsPathClear(brainTarget)) BrainPickNewTarget();
                }
            }
        }

        // Поворот морды
        if (!brainPaused && brainSpeed > 0.01f)
        {
            Vector2 dir = brainTarget - (Vector2)transform.position;
            if (Mathf.Abs(dir.x) > 0.01f)
                brainFacing = dir.x >= 0f ? 1f : -1f;
        }

        // Отправка на сервер ~15 Hz
        brainSendTimer += Time.deltaTime;
        if (brainSendTimer >= SendInterval)
        {
            brainSendTimer = 0f;
            CmdReportBrainState(brainTarget, brainSpeed, brainChasing, brainPaused, brainFacing);
        }
    }

    private void BrainDetectPlayer()
    {
        if (NetworkTime.time < brainCooldownUntil)
        {
            brainChasing = false;
            brainPlayer  = null;
            return;
        }

        var hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, playerLayer);
        foreach (var h in hits)
        {
            if (h == null || !h.CompareTag("Player")) continue;
            var nid = h.GetComponentInParent<NetworkIdentity>();
            if (nid == null) continue;
            brainChasing = true;
            brainPlayer  = nid;
            return;
        }

        brainChasing = false;
        brainPlayer  = null;
    }

    private void BrainPickNewTarget()
    {
        for (int i = 0; i < maxTargetAttempts; i++)
        {
            Vector2 c = new Vector2(
                Random.Range(zoneBottomLeft.x, zoneTopRight.x),
                Random.Range(zoneBottomLeft.y, zoneTopRight.y));
            if (BrainIsPathClear(c)) { brainTarget = c; return; }
        }
        brainTarget = new Vector2(
            Random.Range(zoneBottomLeft.x, zoneTopRight.x),
            Random.Range(zoneBottomLeft.y, zoneTopRight.y));
    }

    private bool BrainIsWallAhead()
    {
        if (frontPoint == null) return false;
        RaycastHit2D hit = Physics2D.Linecast(transform.position, frontPoint.position, obstacleLayer);
        return hit.collider != null;
    }

    private bool BrainIsPathClear(Vector2 target)
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position, target, obstacleLayer);
        return hit.collider == null;
    }

    // ══════════════════════════════════════════════
    //  VISUAL (все пиры)
    // ══════════════════════════════════════════════
    private void ClientVisualTick()
    {
        if (animator != null)
        {
            animator.SetBool("IsAngry", syncIsAngry);
            animator.SetBool("IsChill", syncIsChill);
        }

        // Мгновенный флип
        Vector3 s = transform.localScale;
        if (!Mathf.Approximately(s.x, syncFacing))
        {
            s.x = syncFacing;
            transform.localScale = s;
        }

        // Шея
        if (neckPivot == null) return;

        Vector2 pos = transform.position;
        if (!visualInit)
        {
            lastClientPos = pos;
            visualInit    = true;
            return;
        }

        Vector2 delta = pos - lastClientPos;
        lastClientPos = pos;

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector2 instantVel = delta / dt;
        smoothedVelocity = Vector2.Lerp(smoothedVelocity, instantVel, dt * neckVelocitySmoothing);

        if (smoothedVelocity.sqrMagnitude > neckVelocityDeadzone * neckVelocityDeadzone)
        {
            Vector2 worldDir = smoothedVelocity.normalized;
            Vector2 localDir = new Vector2(worldDir.x * Mathf.Sign(syncFacing), worldDir.y);
            float angle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg;
            targetNeckAngle = Mathf.Clamp(angle, -maxHeadAngle, maxHeadAngle);
        }
        else targetNeckAngle = 0f;

        currentNeckAngle = Mathf.LerpAngle(currentNeckAngle, targetNeckAngle, dt * headRotationSpeed);
        neckPivot.localRotation = Quaternion.Euler(0f, 0f, currentNeckAngle);
    }

    // ══════════════════════════════════════════════
    //  HOOKS
    // ══════════════════════════════════════════════
    private void OnSyncAngryChanged(bool _, bool now)
    {
        if (animator != null) animator.SetBool("IsAngry", now);
    }

    private void OnSyncChillChanged(bool _, bool now)
    {
        if (animator != null) animator.SetBool("IsChill", now);
    }

    private Vector2 GetSafePosition(Vector2 currentPosition, Vector2 targetPosition)
    {
        Vector2 direction = targetPosition - currentPosition;
        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return currentPosition;

        direction.Normalize();

        RaycastHit2D hit = Physics2D.CircleCast(
            currentPosition,
            wallCollisionRadius,
            direction,
            distance,
            wallLayer
        );

        if (hit.collider != null)
        {
            return hit.centroid + hit.normal * 0.02f;
        }

        return targetPosition;
    }
}