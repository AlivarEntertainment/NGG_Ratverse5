using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class EnterBabaYaga : MonoBehaviour
{   
    public GameObject MiniGame;
    public PlayerMovement PlayerCont;
    public QuestTaker questTaker;
    public GameObject Boots;
    public void Start()
    {
        Debug.Log("Start");
    }
    public void OnMouseDown()
    {
        Debug.Log("Enter");
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
        PlayerCont._hand.gameObject.SetActive(false);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(false);
        PlayerCont.virtualCamera.enabled = false;
        MiniGame.SetActive(true);
        
    }
    public void EnterButtonable()
    {
        Debug.Log("Enter");
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
        PlayerCont._hand.gameObject.SetActive(false);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(false);
        PlayerCont.virtualCamera.enabled = false;
        MiniGame.SetActive(true);
    }
    public void ExitBabaYaga()
    {
        PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        PlayerCont.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        PlayerCont.rb.gravityScale = 0f;
        PlayerCont._hand.gameObject.SetActive(true);
        PlayerCont.CanvasHead.JoystickFix.gameObject.SetActive(true);
        PlayerCont.virtualCamera.enabled = true;
        MiniGame.SetActive(false);
        StartCoroutine(QuestDone());
        
    }

    public IEnumerator QuestDone()
    {   
        yield return new WaitForSeconds(1.0f);
        Boots.SetActive(true);
        questTaker.OnMinigameDone(1);
    }
}
