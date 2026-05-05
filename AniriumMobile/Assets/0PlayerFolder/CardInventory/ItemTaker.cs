using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Mirror;

[Serializable]
public class IntArrayWrapper
{
    public Item[] innerArray;

    // Optional constructor for easier initialization in code
    public IntArrayWrapper(Item[] array)
    {
        innerArray = array;
    }
}
public class ItemTaker : NetworkBehaviour
{
    public Transform ItemPos;
    public Item FirstItem;
    //public GameObject FirstObject;
    public Item SecondItem;
    public GameObject GettedCardSecond;
    //[SerializeField]public Item[][] Combinations;
    public IntArrayWrapper[] jaggedData;
    public string[] ArrayNames1;
    public string[] Results;
    private bool CanCraft;
    public int FirstId;
    public int SecondId;
    public Hand hand;
    
    [SerializeField] public static bool Reset;
    /*public void GetFirstArray()
    {
        //if(FirstItem != null) return;
        for(int i = 0; i < ArrayNames.Length; i++)
        {
            if(FirstItem.ItemName == ArrayNames[i])
            {
                FirstId = i;
                Debug.Log("Imporoving" + FirstId);
                ImproveState();
                break;
                //int currentId = 0;
                /*Debug.Log("PreImprove");
                if(jaggedData[FirstId].innerArray.Length == 0)
                {   
                    
                    break;
                }*/
                /*for(int b = 0; b < hand.testSystem.Items.Count; b++)
                {
                    if(hand.testSystem.deckData[i].Title == FirstItem.ItemName)
                    {
                        currentId = i;
                        if()
                        Debug.Log(i);
                    }
                }
                //break;
            }
        }

        //FirstObject
    }
    public void MultiplyItems(GameObject SecondCard)
    {
        for(int a = 0; a < jaggedData[FirstId].innerArray.Length; a++)
        {
            if(SecondItem.ItemName == jaggedData[FirstId].innerArray[a].ItemName)
            {
                Debug.Log("Multik " + jaggedData[FirstId].innerArray[a].ItemName);
                
                CreateMultiplication(SecondCard);

            }
        }
    } */
    public void CheckMulituplicable()
    {
        Debug.Log("CheckingMul In Taker");
        for(int i = 0; i < ArrayNames1.Length; i++)
        {
            if(FirstItem.ItemName == ArrayNames1[i])
            {
                FirstId = i;
            }
            if(SecondItem.ItemName == ArrayNames1[i])
            {
                SecondId = i;
            }
        }
        if(SecondItem.ItemName == jaggedData[FirstId].innerArray[1].ItemName)           /*|| ((jaggedData[b].innerArray[1] == FirstItem || jaggedData[b].innerArray[0] == SecondItem)))*/
        {   
            Debug.Log("МОЖНО КРАФТИТЬ!!! ПРЕДМЕТЫ СОЧЕТАЮТСЯ");
            CanCraft = true;
            DetectResult();
        }
            
        
    }
    public void DetectResult()
    {   
        if(!CanCraft) return;
        for(int g = 0; g < hand.testSystem.Items.Count; g++)
        {   
            Item CurrentItem = hand.testSystem.Items[g].GetComponent<Item>();
            if(Results[FirstId] == CurrentItem.ItemName)
            {
                    Debug.Log("~~~~~~~~~~РЕЗУЛЬТАТОМ БУДЕТ" + CurrentItem.ItemName);
                    CanCraft = false;
                    Multiplicate(g);
            }
        }
    }
    public void Multiplicate(int ResId)
    {
        NetworkIdentity FirstItemId = FirstItem.gameObject.GetComponent<NetworkIdentity>();
        NetworkIdentity SecondItemId = SecondItem.gameObject.GetComponent<NetworkIdentity>();
        PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        playerCreator.UpdateTaker(ResId, FirstItemId, SecondItemId);
    }
    /*public void CreateMultiplication(GameObject SecondCard)
    {   
        Debug.Log("CreateMultiplic");
        int currentId = 0;
        int SecondStateId = 0;
        for(int i = 0; i < hand.testSystem.Items.Count; i++)
        {
            if(hand.testSystem.deckData[i].Title == FirstItem.ItemName)
            {
                currentId = i;
                Debug.Log(i);
            }
        }
        for(int a = 0; a < hand.testSystem.Items.Count; a++)
        {
            if(hand.testSystem.deckData[currentId].nextState.Title == hand.testSystem.deckData[a].Title)
            {
                SecondStateId = a;
                Debug.Log(a + "Multiplic");
            }
        }
        Destroy(SecondCard);
        Debug.Log("Fake Card Die");
        PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        playerCreator.PlayerImproveState(SecondStateId, new Vector2(ItemPos.position.x, ItemPos.position.y), netId);
        Destroy(SecondCard);
        //Clearing();
        //FirstItem = SpawnedItem;
    }
    public void ImproveState()
    {   
        int currentId = 0;
        for(int b = 0; b < hand.testSystem.Items.Count; b++)
        {
            if(hand.testSystem.deckData[b].Title == FirstItem.ItemName)
            {
                currentId = b; 
                GameObject nextState = hand.testSystem.Items[currentId].GetComponent<Item>().nextState[0].gameObject;

                break;
            }
        }
       /* 
        GameObject SpawnedObj = Instantiate(nextState, ItemPos.position, Quaternion.identity);
        Item SpawnedItem = SpawnedObj.GetComponent<Item>();
        SpawnedItem.Tester = hand.testSystem;

        Destroy(FirstItem.gameObject);
        FirstItem = null;
        FirstId = 0;
        hand = null;
        //Clearing();
    }
    public void Update()
    {
        if(Reset)
        {
            Debug.Log("RESEEET");
        }
    }
    public void Clearing()
    {   
        Debug.Log("ResetTaker");
        Destroy(FirstItem.gameObject);
        Destroy(SecondItem.gameObject);

        FirstItem = null;
        SecondItem = null;
        FirstId = 0;
        hand = null;
        GettedCardSecond = null;
    }*/
}
