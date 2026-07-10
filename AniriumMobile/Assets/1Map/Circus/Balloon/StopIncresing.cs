using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopIncresing : MonoBehaviour
{   

    public BallonIncreasing ballonIncresing;
    public EnterBabaYaga enterBabaYaga;
    public QuestTaker questTaker;
    public void OnMouseDown()
    {
        if(ballonIncresing.AddZ >= 235)
        {
            questTaker.OnMinigameDone(1);
            enterBabaYaga.ExitBabaYaga();
        }
    }
}
