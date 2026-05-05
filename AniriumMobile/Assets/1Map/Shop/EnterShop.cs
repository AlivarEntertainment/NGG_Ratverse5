using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class EnterShop : MonoBehaviour
{
   public GameObject Shop;
    public PlayerMovement PlayerCont;
    public void Start()
    {
        Debug.Log("Start");
    }
    public void OnMouseDown()
    {
        Debug.Log("Enter");
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
        //PlayerCont._hand.gameObject.SetActive(false);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(false);
        PlayerCont.virtualCamera.enabled = false;
        Shop.SetActive(true);
        
    }
}
