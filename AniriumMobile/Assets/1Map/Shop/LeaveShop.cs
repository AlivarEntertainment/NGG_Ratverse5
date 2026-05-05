using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class LeaveShop : MonoBehaviour
{   
     public PlayerMovement PlayerCont;
     public GameObject Shop;
     public void OnMouseDown()
    {
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        PlayerCont.rb.gravityScale = 0f;
        PlayerCont._hand.gameObject.SetActive(true);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(true);
        PlayerCont.virtualCamera.enabled = true;
        Shop.SetActive(false);
        //StartCoroutine(QuestDone());
        
    }
}
