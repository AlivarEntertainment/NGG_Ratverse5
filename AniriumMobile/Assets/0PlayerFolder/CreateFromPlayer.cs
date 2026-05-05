using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class CreateFromPlayer : NetworkBehaviour
{   
    public int _currendID;
    public Card _getCard;
    
    public GameObject SpawnedObj;
    public Hand hand;
    int ResId;
    [SerializeField] public List<GameObject> Items = new List<GameObject>();
    
    [Command]
    public void CmdItemTake_Server(GameObject ItemObj)
    {   
        RpcItemTake_Client(ItemObj);
        ItemObj.gameObject.SetActive(false);
    }
    [ClientRpc]
    void RpcItemTake_Client(GameObject ItemObj)
    {
        Debug.Log("CLIENT: ItemTake");
        ItemObj.gameObject.SetActive(false);
        //CmdItemTake_Server()
        // Code to update the game state on clients
    }
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    [Command]
    public void CmdSpawnCard_Server(int CurrendID)
    {   
        Debug.Log("SERVER: Spawn card, id - " + CurrendID);
        Vector3 SpawnPos = new Vector3(transform.position.x + 1, transform.position.y + 1, 0);
        SpawnedObj = Instantiate(Items[CurrendID], SpawnPos, Quaternion.identity);
        NetworkServer.Spawn(SpawnedObj);
        RpcSpawnCard_Client(CurrendID);
    }
     [ClientRpc]
    void RpcSpawnCard_Client(int CurrendID)
    {   
        Debug.Log("CLIENT: Spawn card, id - " + CurrendID + "BABA");
        /*Vector3 SpawnPos = new Vector3(transform.position.x + 1, transform.position.y + 1, 0);
        SpawnedObj = Instantiate(Items[CurrendID], SpawnPos, Quaternion.identity);
        NetworkServer.Spawn(SpawnedObj);
        AddTester(SpawnedObj.GetComponent<Item>());*/
    }
    public void AddTester(Item SpawnedItem)
    {
        SpawnedItem.Tester = _getCard.hand.testSystem;
    }
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    
    [Command]
    public void CmdDropInactive_Server(GameObject _original, Vector3 ActivePos)
    {   
        RpcDropInactive_Client(_original, ActivePos); 
        _original.transform.position = ActivePos;
        _original.SetActive(true);    
        Debug.Log("SERVER: Active card, id - " + _original.name);
    }
    [ClientRpc]
    void RpcDropInactive_Client(GameObject _original, Vector3 ActivePos)
    {
        _original.transform.position = ActivePos;
        _original.SetActive(true);   
        Debug.Log("Client: Active card, id - " + _original.name); 
    }
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    [Command]
    public void CmdSpawnTaker_Server(int CurrendID, GameObject itemTaker)
    {   
        Debug.Log("SERVER: Spawn card in TAKER, id - " + CurrendID);
        //ItemTaker _taker = itemTaker.GetComponent<ItemTaker>(); 
        SpawnedObj = Instantiate(Items[CurrendID], new Vector2(itemTaker.transform.position.x, itemTaker.transform.position.y + 2.5f), Quaternion.identity);
        NetworkServer.Spawn(SpawnedObj);
        uint spawnedNetId = SpawnedObj.GetComponent<NetworkIdentity>().netId;


        Item SpawnedItem = SpawnedObj.GetComponent<Item>();
        ItemTaker taker = itemTaker.gameObject.GetComponent<ItemTaker>();


        NetworkIdentity takerIdentity = itemTaker.GetComponent<NetworkIdentity>();
        uint takerNetId = takerIdentity.netId;
        if(taker.FirstItem == null || taker.FirstItem.gameObject.activeSelf == false)
        {
            taker.FirstItem = SpawnedItem;
        }
        else
        {
            taker.SecondItem = SpawnedItem;
            taker.CheckMulituplicable();
            Debug.Log("Checking" + taker.name);
        }
        RpcSpawnTaker_Client(CurrendID, takerNetId, spawnedNetId);
    }
     [ClientRpc]
    public void RpcSpawnTaker_Client(int CurrendID, uint takerNetId, uint spawnedNetId)
    {   
        Debug.Log("CLIENT: Spawn card, id - " + CurrendID + "DEDA1212");

         if (!NetworkClient.spawned.TryGetValue(takerNetId, out NetworkIdentity itemTaker))
            {
                Debug.LogError($"Не найден объект с netId {takerNetId}");
                return;
            }
            if (!NetworkClient.spawned.TryGetValue(spawnedNetId, out NetworkIdentity spawnedObj))
            {
                Debug.LogError($"Не найден объект с netId {spawnedNetId}");
                return;
            }

            ItemTaker taker = itemTaker.GetComponent<ItemTaker>();


             if (spawnedObj != null)
            {
                Item spawnedItem = spawnedObj.GetComponent<Item>();
                if (taker.FirstItem == null || taker.FirstItem.gameObject.activeSelf == false)
                {
                    taker.FirstItem = spawnedItem;
                }
                    
                else
                {
                    taker.SecondItem = spawnedItem;
                    taker.CheckMulituplicable();
                    Debug.Log("Checking");
                }
            }
    }
    [Command]
    public void CmdMultiplyTaker_Server(int ResName2, NetworkIdentity FirsId2, NetworkIdentity SecondId2)
    {
        GameObject First1 = FirsId2.gameObject;
        GameObject Second1 = SecondId2.gameObject;
        GameObject SpawnedResult = Instantiate(Items[ResName2], new Vector2(First1.gameObject.transform.position.x, First1.gameObject.transform.position.y), Quaternion.identity);
        NetworkServer.Spawn(SpawnedResult);
        
        
        Destroy(First1.gameObject);
        Destroy(Second1.gameObject);
        Debug.Log("SERVER!!!___Destroyed" + ResName2);

        RPCMultiplyTaker_Client(ResName2, FirsId2, SecondId2);
    }
    [ClientRpc]
    public void RPCMultiplyTaker_Client(int ResNumber, NetworkIdentity FirsId2, NetworkIdentity SecondId2)
    {
        GameObject First1 = FirsId2.gameObject;
        GameObject Second1 = SecondId2.gameObject;
        
        //GameObject SpawnedResult = Instantiate(Items[ResNumber], new Vector2(First1.gameObject.transform.position.x, First1.gameObject.transform.position.y), Quaternion.identity);
        //NetworkServer.Spawn(SpawnedResult);
        
        Debug.Log("CLIENT !!!___Destroyed" + ResNumber);
    }








        /*if(SpawnedObj != null){
            Item SpawnedItem = SpawnedObj.GetComponent<Item>();
            Debug.Log("before");
            //_taker.FirstItem = SpawnedObj.GetComponent<Item>();
            
            if(taker.FirstItem == null || taker.FirstItem.gameObject.activeSelf == false)
            {
                taker.FirstItem = SpawnedItem;
            }
            else
            {
                taker.SecondItem = SpawnedItem;
                taker.CheckMulituplicable();
                Debug.Log("Checking");
            }
        
            Debug.Log("after");
            
        }
        //------Item SpawnedItem = SpawnedObj.GetComponent<Item>();
        
        /*Vector3 SpawnPos = new Vector3(transform.position.x + 1, transform.position.y + 1, 0);
        SpawnedObj = Instantiate(Items[CurrendID], SpawnPos, Quaternion.identity);
        NetworkServer.Spawn(SpawnedObj);
        */
        //AddTaker(SpawnedObj.GetComponent<Item>());
    
    public void AddTaker(Item SpawnedItem)
    {
        SpawnedItem.Tester = _getCard.hand.testSystem;
    }
//~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~УЛУЧШИТЬ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
   /* [Command]
    public void CmdImproveState_Server(int SecondID, Vector2 itemPos, uint NetId1)
    {   
        Debug.Log("SERVER: IMPROVE card in TAKER, id - " + SecondID);
        Debug.Log("CmdImproveState_Server");
        if (NetworkClient.spawned.TryGetValue(NetId1, out NetworkIdentity identity))
        {
            ItemTaker itemT = identity.GetComponent<ItemTaker>();
            if (itemT != null)
            {   
                Debug.Log("22Clear SOOn");
                Destroy(itemT.FirstItem.gameObject);
                Destroy(itemT.SecondItem.gameObject);
            }
        }
        /*if (SecondID < 0 || SecondID >= Items.Count || Items[SecondID] == null)
        {
            Debug.LogError($"Invalid item ID: {SecondID}");
            return;
        }
        
        if (Items[SecondID].GetComponent<NetworkIdentity>() == null)
        {
            Debug.LogError("Prefab missing NetworkIdentity!");
            return;
        }
        //Vector2 SpawnPos = new Vector2(itemPos.transform.position.x, itemPos.transform.position.y +2.5f);
        GameObject spawnedObj12 = Instantiate(Items[SecondID], itemPos, Quaternion.identity);
       //ItemTaker.Reset = true;
        NetworkServer.Spawn(spawnedObj12);
        if (NetworkServer.spawned.TryGetValue(NetId1, out NetworkIdentity identity))
        {
            ItemTaker itemT = identity.GetComponent<ItemTaker>();
            if (itemT != null)
            {   
                Debug.Log("Clear SOOn");
                itemT.Clearing();
            }
        }
        RpcImproveState_Client(SecondID, itemPos, NetId1);
        
    }
    [ClientRpc]
    public void RpcImproveState_Client(int SecondID, Vector2 itemPos, uint NetId1)
    {   
         //if (!isClient) return;

        Debug.Log("CLIENT: IMPROVE card in TAKER, id - " + SecondID);
         Debug.Log("RpcImproveState_Client");
        if (NetworkClient.spawned.TryGetValue(NetId1, out NetworkIdentity identity))
        {
            ItemTaker itemT = identity.GetComponent<ItemTaker>();
            if (itemT != null)
            {   
                Debug.Log("22Clear SOOn");
                Destroy(itemT.FirstItem.gameObject);
                Destroy(itemT.SecondItem.gameObject);
            }
        }
    }*/
     
}
