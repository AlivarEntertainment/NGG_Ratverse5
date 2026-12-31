using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class ButtonsSelecting : MonoBehaviour
{   
    public PlayerMover Player;
    [SerializeField] private bool NeedToFind;
    public void FixedUpdate()
    {   
        if(NeedToFind)
        {
            GameObject[] PlayerObj = GameObject.FindGameObjectsWithTag("Player");
            for(int i = 0; i < PlayerObj.Length; i++)
            {   
                Debug.Log(PlayerObj.Length);
                if(PlayerObj[i].gameObject.GetComponent<NetworkIdentity>().isLocalPlayer == true)
                {
                    Player = PlayerObj[i].GetComponent<PlayerMover>();
                    NeedToFind = false;
                }
            }
            Array.Clear(PlayerObj, 0, PlayerObj.Length);
        }


    }
   /* public void Start()
    {
        Player = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMover>();
    }*/
    public void OnMoveButtonClick(int Value)
    {
        Player.OnChangePosButtonClick(Value);
    }
    public void OnChangeLock()
    {
        Player.ChangeLockStatus();
    }
}
