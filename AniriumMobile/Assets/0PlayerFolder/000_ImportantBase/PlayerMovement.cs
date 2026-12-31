// PlayerMovement.cs (в DesktopHost и WebGLClient)
using UnityEngine;
using Mirror;
using System.Collections;
using System.Collections.Generic;
using System;
using Cinemachine;
using TMPro;
//using Joystick;
public class PlayerMovement : NetworkBehaviour //ЭТО МОБИЛЬНЫЙ ИГРОК!!!
{   
    public PlayerData data;
    public int dataId;
    public string PlayerName;
    public GameObject SpawnedObj;
    //public GameObject PlayerObject;
    public TextMeshPro PlayerText;
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public DynamicJoystick Joystick;
    public CinemachineVirtualCamera virtualCamera;
    public UIControlls CanvasHead;
    public GameObject CameraHandler;
    public Hand _hand;
    public float totalDistance;
    Vector3 oldPos;
    [Space]
    [Header("Animation")]
    public Animator animator;
    public NetworkAnimator networkAnimator;
    public bool facingRight;
    public bool Travelling;
    //public GameObject FishingRod;
    public CreateFromPlayer createFromPlayer;
    public override void OnStartClient()
    {
        Debug.Log($"[CLIENT] OnStartClient: isLocalPlayer = {isLocalPlayer}");
        if(isLocalPlayer)
        {   
            dataId = ConnectionData.Instance.Color;
            //animator = this.transform.Find("RatBody").GetComponent<Animator>();
            //this.GetComponent<NetworkAnimator>().animator = animator;
            //CmdSendNumber(dataId);
        }
        StartCoroutine(ChildSetup());
        
    }
    public override void OnStartLocalPlayer()
    {   
        base.OnStartLocalPlayer();
        SetUpPlayer();
        //StartCoroutine(ChildSetup());
        //UpdateChild();
        /*if(SpawnedObj == null)
        {
            
            Debug.Log("IF");
        }
        else
        {
            RpcSetup_Client(SpawnedObj);
            Debug.Log("ELSE");
        }*/
    }
   /* public override void OnStartLocalPlayer()
    {   
        //dataId =  connectionToClient.connectionId;
        
        //
    } */  
    public void SetUpPlayer()
    {
        //Debug.Log(data.PlayerId);
        PlayerDataManager dataManager = NetworkManager.singleton.GetComponent<PlayerDataManager>();
        Debug.Log("BadSetup");
        StartCoroutine(StarSetup());
        //CmdSetup_Server();

    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        //rb.bodyType = RigidbodyType2D.Kinematic;
    }
    public void Start()
    {   

        CanvasHead = GameObject.Find("Canvas").GetComponent<UIControlls>();
        Joystick = CanvasHead.JoystickFix;
        if(isLocalPlayer) 
        { 
            CameraHandler = CanvasHead.CameraObj;;
            CameraHandler.SetActive(true); 
            virtualCamera = GameObject.Find("Virtual Camera").GetComponent<CinemachineVirtualCamera>();
            virtualCamera.Follow = this.gameObject.transform;
            _hand = CanvasHead.hand;
            animator = GetComponentInChildren<Animator>();
        }
        animator = GetComponentInChildren<Animator>();
        /*animator = this.transform.Find("RatBody").GetComponent<Animator>();
        this.GetComponent<NetworkAnimator>().animator = animator;
        oldPos = transform.position;*/
        
        
        //virtualCamera.Follow = this.gameObject.transform;
    }
    void FixedUpdate()
    {   
        
        if(animator == null)
        {
                if(dataId == 0)
                {
                    animator = transform.Find("0Player1_Purple(Clone)").GetComponent<Animator>();
                }
                if(dataId == 1)
                {
                    animator = transform.Find("1Player1Yellow(Clone)").GetComponent<Animator>();
                }
                if(dataId == 2)
                {
                    animator = transform.Find("2Player1Blue(Clone)").GetComponent<Animator>();
                }
                if(dataId == 3)
                {
                    animator = transform.Find("3Player1Wood(Clone)").GetComponent<Animator>();
                }
        }
        if (!isLocalPlayer || !isOwned) return;
        if(Travelling == true)
        {
            TraveledDistance();
        }
        Vector2 input = new Vector2(
            Joystick.Horizontal,
            Joystick.Vertical
        ).normalized;

        
        rb.MovePosition(rb.position + input * moveSpeed * Time.deltaTime);
        if (Joystick.Horizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if (Joystick.Horizontal < 0 && facingRight)
        {
            Flip();
        }
        if(Joystick.Horizontal != 0 || Joystick.Vertical != 0)
        {
            animator.SetBool("IsRunning", true);
            
        }
        else
        {
            animator.SetBool("IsRunning", false);
           
        }
        //Debug.Log($"[PLAYER] Движение: {rb.position}");
    }
    public void TraveledDistance()
    {
        Vector3 distanceVector = transform.position - oldPos;
        float distanceThisFrame = distanceVector.magnitude;
        totalDistance += distanceThisFrame;
        oldPos = transform.position;
        CanvasHead.accelaretionText.text = totalDistance.ToString();
    }
    IEnumerator StarSetup()
    {
        yield return new WaitForSeconds(0.5f);
        dataId = ConnectionData.Instance.Color;
        CmdSetup_Server(dataId);
    }
    public IEnumerator ChildSetup()
    {   
        yield return new WaitForSeconds(1.5f);
        CmdUpdateChild_Server();
    }
    public void Flip()
    {
        facingRight = !facingRight;

        // Get the current scale
        Vector3 currentScale = transform.localScale;

        // Flip the x component of the scale
        currentScale.x *= -1;

        // Apply the new scale
        transform.localScale = currentScale;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    [Command]
    public void CmdSetup_Server(int value)
    {   
         if (!NetworkServer.active) return;
        Debug.Log("Setup_SERVER");
        dataId = ConnectionData.Instance.Color;
        data = NetworkManager.singleton.GetComponent<PlayerDataManager>().Players[dataId];
        GameObject PlayerObject = Instantiate(data.PlayerGameObject, this.transform.position, Quaternion.identity);
        NetworkServer.Spawn(PlayerObject, this.gameObject);
        Debug.Log(PlayerObject.name);
        PlayerObject.GetComponent<NetworkParentSync>().SetParent(this.gameObject);
        if(dataId == 0)
        {
            animator = transform.Find("0Player1_Purple(Clone)").GetComponent<Animator>();
        }
        if(dataId == 1)
        {
            animator = transform.Find("1Player1Yellow(Clone)").GetComponent<Animator>();
        }
        if(dataId == 2)
        {
            animator = transform.Find("2Player1Blue(Clone)").GetComponent<Animator>();
        }
        if(dataId == 3)
        {
            animator = transform.Find("3Player1Wood(Clone)").GetComponent<Animator>();
        }
        //networkAnimator = transform.Find("0Player1_Purple(Clone)").GetComponent<NetworkAnimator>();
        //this.GetComponent<NetworkAnimator>().animator = animator;
        RpcSetup_Client(PlayerObject);
    }
    [ClientRpc]
    void RpcSetup_Client(GameObject Spawned)
    {   
        //if (!NetworkServer.active) return;
        Debug.Log("Setup_Client 1");
        //Spawned.GetComponent<NetworkParentSync>().SetParent(this.gameObject);
        SpawnedObj = Spawned;
        Debug.Log(Spawned.name + "13");
        //animator = transform.Find("0Player1_Purple").GetComponent<Animator>();
        //animator = transform.Find("0Player1_Purple(Clone)").GetComponent<Animator>();
        //this.GetComponent<NetworkAnimator>().animator = animator;
        //networkAnimator = transform.Find("0Player1_Purple(Clone)").GetComponent<NetworkAnimator>();
        PlayerText.text = CanvasHead.Player_Name;
    }

    [Command]
    public void CmdUpdateChild_Server()
    {
        if (!NetworkServer.active)
        {
            StartCoroutine(ChildSetup());
            Debug.Log("RETUUUURN");
            return;
        }
        else
        {   
            Debug.Log("Servereeeerr");
            //animator = GetComponentInChildren<Animator>();
            //this.GetComponent<NetworkAnimator>().enabled = true;
            //this.GetComponent<NetworkAnimator>().animator = animator;
            RpcUpdateChild_Client();
        }
    }
    [ClientRpc]
     public void RpcUpdateChild_Client()
    {   
        if (!NetworkServer.active) return;
        NetworkParentSync parentSynct = GetComponentInChildren<NetworkParentSync>();
        //animator = GetComponentInChildren<Animator>();
        //this.GetComponent<NetworkAnimator>().enabled = true;
        //this.GetComponent<NetworkAnimator>().animator = animator;
        if(parentSynct != null)
        {
            parentSynct.SetParent(this.gameObject);
            Debug.Log("SetParentIE");
        }
    }
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void PickUp(GameObject ItemObj)
    {   
        Debug.Log("Pick Up");
        createFromPlayer.CmdItemTake_Server(ItemObj);
    }
    public void SpawnCard(int CurrendID, Card GetCard)
    {   
        createFromPlayer.CmdSpawnCard_Server(CurrendID);
        createFromPlayer._getCard = GetCard;
    }

//~~~~~~~~~~~~~~~~~~~~~TAKER ОБА ПРЕДМЕТА!!!! (ВЫЗЫВАЕТСЯ ВРОДЕ БЫ С КАРТЫ)
    public void SpawnInTaker(int currendID, GameObject _itemTaker)
    {   
        Debug.Log("Plaayer");
        createFromPlayer.CmdSpawnTaker_Server(currendID, _itemTaker);
    }

//~~~~~~~~~~~~~~~~~~~~~TAKER ОБЪЕДИНИТЬ ОБА ПРЕДМЕТА (ВЫЗЫВАЕТСЯ В ITEM-TAKER)

    public void UpdateTaker(int ResId1, NetworkIdentity FirsId, NetworkIdentity SecondId)
    {   
        Debug.Log("Plaayer ---- UDPATE");
        createFromPlayer.CmdMultiplyTaker_Server(ResId1, FirsId, SecondId);
    }



//~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    public void DropInactive(GameObject _original, Vector3 ActivePos)
    {
        createFromPlayer.CmdDropInactive_Server(_original, ActivePos); 
    }
   /* public void PlayerImproveState(int SecondID, Vector2 itemPos, uint NetId1)
    {   
         // 1. КРИТИЧЕСКАЯ ПРОВЕРКА: только локальный игрок может вызывать команды
        if (!isLocalPlayer)
        {
            Debug.LogError("Only local player can call commands!");
            return;
        }
        
        // 2. Находим позицию источника ЛОКАЛЬНО (не передаём GameObject!)
        if (!NetworkClient.spawned.TryGetValue(NetId1, out NetworkIdentity sourceIdentity))
        {
            Debug.LogError("Source object not found on client!");
            return;
        }
        Debug.Log("Plaayer12");
        createFromPlayer.CmdImproveState_Server(SecondID, itemPos, NetId1);
        //CmdClearTaker_Server(itemPos);
    }*/
    
}