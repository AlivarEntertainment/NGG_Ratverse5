using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisingSpot : MonoBehaviour
{   
    public PlayerMovement playerMovement;
    public Transform SpawnWavesPos;
    public Fishing GettedFising;
    public GameObject WavesObj;
    public void OnTriggerEnter2D(Collider2D OtherPlayer)
    {
        if(OtherPlayer.gameObject.tag == "Player")
        {
            if(OtherPlayer.GetComponent<PlayerMovement>().isLocalPlayer)
            {   
                playerMovement = OtherPlayer.GetComponent<PlayerMovement>();
                EnteredSpot();
            }
        }
    }
    public void OnTriggerExit2D(Collider2D OtherPlayer)
    {
        if(OtherPlayer.gameObject.tag == "Player")
        {
            playerMovement = OtherPlayer.GetComponent<PlayerMovement>();
            //playerMovement.FishingRod.SetActive(false);
            Destroy(GettedFising);
            playerMovement.animator.SetBool("IsFishing", false);
        }
    }
    public void EnteredSpot()
    {
        GettedFising = playerMovement.gameObject.AddComponent<Fishing>();
        GettedFising.fisingSpot = this;
        GettedFising.enabled = true;
        playerMovement.animator.SetBool("IsFishing", true);

    }
    public void CanStartFishing()
    {   
        Debug.Log("Can");
       // playerMovement.FishingRod.SetActive(true);
        GettedFising.StartCoroutine("FishTime");
        GettedFising.enabled = true;
    }
    
}
