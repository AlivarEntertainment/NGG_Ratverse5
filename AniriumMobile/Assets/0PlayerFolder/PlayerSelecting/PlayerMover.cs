using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using TMPro;
public class PlayerMover : NetworkBehaviour
{   
    public int PlayerPosition;
    public bool Locked;
    [Header("Name")]
    public TextMeshProUGUI PlayerName;
    public override void OnStartClient()
    {
        base.OnStartClient();
        ShowName(ConnectionData.Instance.PlayerName);
        Debug.Log("Start");
    }
    
    //public 
    public void OnChangePosButtonClick(int ChangeValue)
    {   
        if(Locked == false)
        {  
            Cmd_ChangePos(ChangeValue);
        }
    }
    [Command]
    public void Cmd_ChangePos(int posChanger)
    {   
        if(posChanger > 0)
        {
            if((PlayerPosition + posChanger) == 4)
            {
                PlayerPosition = 0;
            }
            else
            {
                PlayerPosition += posChanger;
            }
        }
        else 
        {
            if((PlayerPosition + posChanger) == -1)
            {
                PlayerPosition = 3;
            }
            else
            {
                PlayerPosition += posChanger;
            }
        }


        //PlayerPosition += posChanger;
        RPC_ChangePos(PlayerPosition, transform);
    }
    [ClientRpc]
    public void RPC_ChangePos(int posChanger, Transform PlayerPos)
    {
        PlayerPosition = posChanger;
    }
//~~~~~~~~~~~ЗАЛОЧИТЬСЯ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void ChangeLockStatus()
    {
        Locked = !Locked;
        Cmd_LockPlayer(Locked);
        if(Locked == true)
        {
            ConnectionData.Instance.Color = PlayerPosition;
        }
    }
    [Command]
    public void Cmd_LockPlayer(bool NewStatus)
    {
        Locked = NewStatus;
        RPC_LockPlayer(NewStatus);
    }
    [ClientRpc]
    public void RPC_LockPlayer(bool NewStatus)
    {
        Locked = NewStatus;
    }


//~~~~~~~~~~~~~~~~~ВЫСТАВИТЬ ИМЯ~~~~~~~~~~~~~
    [Command]
    public void ShowName(string name)
    {
        //name = ConnectionData.Instance.PlayerName;
        PlayerName.text = name;
        RPC_ShowName(name);
    }
    [ClientRpc]
    public void RPC_ShowName(string name)
    {
        PlayerName.text = name;
    }
}
