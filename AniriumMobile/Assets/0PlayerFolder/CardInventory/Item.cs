using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Item : NetworkBehaviour
{   
    private NetworkIdentity IItemIdentity;
    public int _itemId;
    public string ItemName;
    public TestSystem Tester;
    
    public Item[] nextState;
    
    public void Start()
    {
        Tester = GameObject.Find("CardsAndItems").GetComponent<TestSystem>();
        IItemIdentity = GetComponent<NetworkIdentity>();

       // IItemIdentity.HadAuthority = true;
        //IItemIdentity.
        //OnStartAuthority();
    }
    private void OnMouseDown()
    {   
        Debug.Log("Entered");
        PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();

        playerCreator.PickUp(this.gameObject);
        Tester.AddCardByTester(_itemId, this.gameObject);
        this.gameObject.SetActive(false);
        //RpcItemTake_Client();
        //CmdPickupItem();
        
    }
}
