using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class StartMovingQuest : MonoBehaviour
{
    public UIControlls uIControlls;
    public bool QuestTook;
    public bool QuestDone = false;
    public PlayerMovement PlayerCont;
     public QuestTaker questTaker;
    public QuestTaker EnotTaker;
    public void FixedUpdate()
    {
        if(QuestTook)
        {   
            Debug.Log("Quest1212");
            if(PlayerCont.totalDistance >= 2000.0f)
            {
                Debug.Log("QuestDone");
                PlayerCont.Travelling = false;
                uIControlls.accelaretionText.text = "Квест выполнен";
                QuestDone = true;
            }
        }
    }
    public void OnMouseDown()
    {   
        if(QuestTook == false)
        {
            QuestTook = true;
            uIControlls.accelaretionText.gameObject.SetActive(true);
            PlayerCont = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
            PlayerCont.totalDistance = 0;
            PlayerCont.Travelling = true;
        }
        else if (QuestDone == true)
        {
            QuestTook = false;
            QuestDone = false;
            questTaker.OnMinigameDone(1);
        }
    }
}