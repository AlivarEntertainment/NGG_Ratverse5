using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class OpenScroll : NetworkBehaviour
{
   [SerializeField]private MinigameData minigameDate;
    public PlayerMovement PlayerCont;
    public GameObject ScrollObj;
    public SetUpScrool setUpScrool;
    public EnterBabaYaga startMinigame;
    public void OnMouseDown()
    {
        Debug.Log("Enter");
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
        PlayerCont._hand.gameObject.SetActive(false);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(false);
        //PlayerCont.virtualCamera.enabled = false;
        ScrollObj.SetActive(true);
        setUpScrool.SetUp(minigameDate, this);
    }
    public void OnSurrenderScroll()
    {
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        PlayerCont.rb.gravityScale = 0f;
        PlayerCont._hand.gameObject.SetActive(true);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(true);
        PlayerCont.virtualCamera.enabled = true;
        ScrollObj.SetActive(false);
    }
}
