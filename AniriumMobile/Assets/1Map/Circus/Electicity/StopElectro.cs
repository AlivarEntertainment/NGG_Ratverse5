using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopElectro : MonoBehaviour
{
    public EnterBabaYaga enterBabaYaga;
    public QuestTaker questTaker;
    public int DoneQuestId = 0;
    public void OnMouseDown()
    {
        questTaker.OnMinigameDone(DoneQuestId);
        enterBabaYaga.ExitBabaYaga();
        
    }
}
