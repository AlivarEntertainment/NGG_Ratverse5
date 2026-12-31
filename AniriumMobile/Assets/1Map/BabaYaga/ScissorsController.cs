using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Mirror;
using Cinemachine;
using TMPro;
public class ScissorsController : MonoBehaviour
{   
    [Header("Transforms")]
    public Transform UpTransform;
    public Transform DownTransform;
    public Transform TargetPosition;
    private Vector2 newTarget;
    [Space]
    [Header("Unsoarted")]
    [Space]
    public float SpeedY;
    public GameObject SccisorsObject;
    public bool MoveVertical;
    public bool CutHorizontal;
    public PlayerMovement PlayingPlayer;
    public EnterBabaYaga babaYaga;
    private bool CanClick = true;
    [Space]
    [Header("Score")]
    public int TottalScore;
    [SerializeField] private TMP_Text ScoreText;

    [Header("SwithcLegs")]
    public int CurrentLeg = -1;
    public GameObject[] Legs;
    public Transform[] CameraPoses;
     public CinemachineVirtualCamera virtualCamera;

    void Start()
    {   
        MoveVertical = true;
        PlayingPlayer = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        PlayingPlayer._hand.uIControlls.gameObject.SetActive(false);
        TargetPosition = UpTransform;
        SccisorsObject.transform.position = DownTransform.position;
        ChangeLeg();
    }
    private void OnMouseDown()
    {   
        if(CanClick == true)
        {
             MoveVertical = false;
            newTarget = new Vector2(SccisorsObject.transform.position.x + 100, SccisorsObject.transform.position.y);
            CutHorizontal = true;
            StartCoroutine(ChangeLegWaiter());
            CanClick = false;
        }
       
    }

    // Update is called once per frame
    void FixedUpdate()
    {   
        if(MoveVertical == true)
        {
            MoveUpDown();
        }
        if(CutHorizontal)
        {
            Cut();
        }
    }
    public void MoveUpDown()
    {
        SccisorsObject.transform.position = Vector2.MoveTowards(SccisorsObject.transform.position, TargetPosition.position, SpeedY);
        if(SccisorsObject.transform.position.y == TargetPosition.position.y)
        {
            if(TargetPosition == UpTransform)
            {
                TargetPosition = DownTransform;
            }
            else
            {
                TargetPosition = UpTransform;
            }
        }
    }
    public void Cut()
    {
        SccisorsObject.transform.position = Vector2.MoveTowards(SccisorsObject.transform.position, newTarget, SpeedY * 0.7f);
        
    }
    public void UpdateText()
    {
        ScoreText.text = TottalScore.ToString();
    }
    public void ChangeLeg()
    {   
        if(CurrentLeg == 1)
        {   
            Legs[CurrentLeg].gameObject.SetActive(false);
        }
        CurrentLeg++;
        if(CurrentLeg == Legs.Length)
        {
            
            StartCoroutine(StopCutting());
            return;
        }
        virtualCamera.Follow = CameraPoses[CurrentLeg];
        SccisorsObject.transform.position = DownTransform.position;
        MoveVertical = true;
        CutHorizontal = false;
        Legs[CurrentLeg].gameObject.SetActive(true);
    }
    IEnumerator ChangeLegWaiter()
    {
        yield return new WaitForSeconds(3f);
        ChangeLeg();
        CanClick = true;
    }
    IEnumerator StopCutting()
    {
        yield return new WaitForSeconds(3f);
        PlayingPlayer._hand.uIControlls.gameObject.SetActive(true);
        babaYaga.questTaker.TargetPrice[1] = Int32.Parse(ScoreText.text);
        babaYaga.ExitBabaYaga();
    }
}
