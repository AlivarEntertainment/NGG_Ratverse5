using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public struct ZoneData
{
    public Vector3 position;
    public Vector2 size;
}
public class DamageCircle : NetworkBehaviour
{   
    
   [SyncVar(hook = nameof(OnTargetChanged))] 
    public NetworkIdentity targetNetworkIdentity; // Синхронизируем NetworkIdentity
    
     [Header("Sync")]
    [SyncVar(hook = nameof(OnZoneDataChanged))] 
    public ZoneData syncedZoneData;
    [Header("References")]
    public Transform targetCircleTransform;

    private static DamageCircle instance;

    [Header("Sides")]
    public Transform circleTransform;
    public Transform topTransform;
    public Transform rightTransform;
    public Transform bottomTransform;
    public Transform leftTransform;
    [Header("CircleParametrs")]
    
    private Vector3 circlePosition;
    private Vector3 circleSize;
    private Vector3 targetCircleSize;
    private Vector3 targetCirclePosition;
    public float circleShrinkSpeed;
    public float ShrinkTimer;
    public void Awake()
    {   
        circleShrinkSpeed = 0.2f;
        instance = this;
        //topTransform = transform.Find("Top");
        targetCircleTransform = transform.Find("TargetZone(Clone)");
        //SetCircleSize(new Vector3(Random.Range(-32, 32), Random.Range(-15, 15)), new Vector3(130, 130));
        //Cmd_GenerateTargetCircle()ж
        
    }
    public void Start()
    {
         targetCircleTransform = transform.Find("TargetZone(Clone)");
            //CmdSetUpZone();
    }
    private void Update()
    {   
        
        if(targetCircleTransform == null)
        {
            targetCircleTransform = targetNetworkIdentity.transform;

        }
        ShrinkTimer -= Time.deltaTime;
        if(ShrinkTimer < 0)
        {
            Vector3 sizeChangeVector = (targetCircleSize - circleSize).normalized;
            Vector3 newCircleSize = circleSize + sizeChangeVector * Time.deltaTime * circleShrinkSpeed;

            
            Vector3 circleMoveDir = (targetCirclePosition - circlePosition).normalized;
            Vector3 newCirclePosition = circlePosition + circleMoveDir * Time.deltaTime * circleShrinkSpeed;

            SetCircleSize(newCirclePosition, newCircleSize);
            float difference = 0.1f;
            if(Vector3.Distance(newCircleSize, targetCircleSize) < difference && Vector3.Distance(newCirclePosition, targetCirclePosition) < difference)
            {
                Cmd_GenerateTargetCircle();
                Debug.Log("Cmd_GenerateTargetCircle();");
            }
        }
    }
     void OnTargetChanged(NetworkIdentity oldTarget, NetworkIdentity newTarget)
    {
        // Этот метод вызовется на всех клиентах при изменении SyncVar
        if (newTarget != null)
        {
            targetCircleTransform = newTarget.transform;
            // Дополнительно: обновите визуал, если нужно
        }
        else
        {
            targetCircleTransform = null;
        }
    }
     [Server]
    public void Cmd_GenerateTargetCircle()
    {   
        if(!isServer) return;
        float ShrinkSizeAmount = Random.Range(5f, 15f);
        Debug.Log("Server - GENERATETARGET");
        Vector3 generatedTargetCircleSize = circleSize - new Vector3(ShrinkSizeAmount, ShrinkSizeAmount);

        if(circleSize.x < 0)
        {
            generatedTargetCircleSize = new Vector3(0.001f, 0.001f);
        }
        
        Vector3 generatedTargetPosition = circlePosition + new Vector3(Random.Range(-ShrinkSizeAmount, ShrinkSizeAmount), Random.Range(-ShrinkSizeAmount, ShrinkSizeAmount));

        ShrinkTimer = 15f;
        targetCircleTransform.position =  generatedTargetPosition;
        targetCircleTransform.localScale =  generatedTargetCircleSize;

        targetCirclePosition = generatedTargetPosition;
        targetCircleSize = generatedTargetCircleSize;


        //SetTargetCircle(generatedTargetPosition, generatedTargetCircleSize, 7f);
        ClientRPC_GenerateTargetCircle(generatedTargetPosition, generatedTargetCircleSize);
    }
    [ClientRpc]
     public void ClientRPC_GenerateTargetCircle(Vector3 targetCircle, Vector3 targetSize)
    {
        //this.ShrinkTimer = 7f;
        targetCircleTransform.position =  targetCircle;
        targetCircleTransform.localScale =  targetSize;
        ShrinkTimer = 15f;
        targetCirclePosition = targetCircle;
        targetCircleSize = targetSize;
        Debug.Log("Client- GENERATETARGET");
    }
   void OnZoneDataChanged(ZoneData oldData, ZoneData newData)
    {
        if (isServer) return;
       // Debug.Log($"[CLIENT] Данные зоны обновлены: {newData.position}, {newData.size}");
        UpdateVisuals(newData.position, newData.size);
    }

    [Server]
    public void SetCircleSize(Vector3 pos, Vector2 size)
    {
        if (!NetworkServer.active) return;
        syncedZoneData = new ZoneData { position = pos, size = size };
        UpdateVisuals(pos, size);
    }

    public void UpdateVisuals(Vector3 position, Vector2 size)
    {
        circlePosition = position;
        circleSize = size;

        transform.position = position;
        circleTransform.localScale = size;
        topTransform.localScale = new Vector3(size.x * 1000, size.y * 1000);
        topTransform. localPosition = new Vector3(0, topTransform.localScale.y * 0.01f / 2 + size.y/2);

        bottomTransform. localScale = new Vector3(size.x * 1000, size.y * 1000);
        bottomTransform.localPosition = new Vector3(0, -topTransform.localScale.y * 0.01f / 2 - size.y/2);
        
        leftTransform.localScale = new Vector3(size.x * 1000, size.y * 1000);
        leftTransform.localPosition = new Vector3(-leftTransform.localScale.x * 0.01f / 2 - size.x/2, 0);

        rightTransform.localScale = new Vector3(size.x * 1000, size.y * 1000);
        rightTransform.localPosition = new Vector3(+leftTransform. localScale.x * 0.01f / 2 + size.x/2, 0);
        // На сервере применяем сразу
        //UpdateVisuals(position, size);
    }
    /*private void SetTargetCircle(Vector3 position, Vector3 size, float ShrinkTimer)
    {   
        this.ShrinkTimer = ShrinkTimer;
        targetCircleTransform.position = position;
        targetCircleTransform.localScale = size;

        targetCirclePosition = position;
        targetCircleSize = size;
    }*/
    private bool IsOutsideCircle(Vector3 position)
    {
        return Vector3.Distance(position, circlePosition) > circleSize.x / 2; 
    }
    public static bool IsOutsideCircle_Static(Vector3 position)
    {
        return instance.IsOutsideCircle(position);
    }

    /*[Server]
    public void CmdSetUpZone()
    {   
        Debug.Log("ClientCmd");
        circlePosition = circlePosition;
        circleSize = circleSize;
        targetCircleSize = targetCircleSize;
        targetCirclePosition = targetCirclePosition;
        ClientSetUpZone(circlePosition, circleSize, targetCircleSize, targetCirclePosition);
    }
    [ClientRpc]
     public void ClientSetUpZone(Vector3 CP, Vector3 CS, Vector3 tS, Vector3 tP)
    {   
        Debug.Log("ClientRpc");
        circlePosition = CP;
        circleSize = CS;
        targetCircleSize = tS;
        targetCirclePosition = tP;
    }*/
}
