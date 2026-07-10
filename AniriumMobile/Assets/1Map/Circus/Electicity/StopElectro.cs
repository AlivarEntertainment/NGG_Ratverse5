using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopElectro : MonoBehaviour
{
    public EnterBabaYaga enterBabaYaga;
    public QuestTaker questTaker;
    public void OnMouseDown()
    {
        questTaker.OnMinigameDone(0);
        enterBabaYaga.ExitBabaYaga();
        
    }
}
