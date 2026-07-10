using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonDie : MonoBehaviour
{   
    public GameObject BallonGmj;
    public void OnTriggerEnter2D(Collider2D Killer)
    {
        if(Killer.gameObject.tag == "Target")
        {
            BallonGmj.SetActive(false);
        }
    }
}
