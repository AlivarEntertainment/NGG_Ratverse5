using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Mirror;

public class StartClientGame : MonoBehaviour
{
    // Start is called before the first frame update
    public UIControlls CanvasHead;
    public void Start()
    {   
        StartCoroutine(GameStarting());
    }
    IEnumerator GameStarting()
    {
        yield return new WaitForSeconds(0.5f);
        NetworkManager.singleton.networkAddress = ConnectionData.Instance.ServerAddress;
        Debug.Log(NetworkManager.singleton.networkAddress);
        NetworkManager.singleton.StartClient(); 
        //PlayerMovement playerMovement =  NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        //CanvasHead.Player_Name = ConnectionData.Instance.PlayerName;
        Debug.Log("Sucsess");
    }
}
