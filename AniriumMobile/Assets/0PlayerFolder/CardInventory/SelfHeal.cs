using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using DG.Tweening;
public class SelfHeal : NetworkBehaviour
{   
    private float holdTimer = 0.0f;
    public Card card;
    public int[] TimeRequiered;
    public int[] HealValuer;
    private bool healed;
    public GameObject Clock;
    public GameObject ClockBlocker;

    public void OnMouseDown()
    {
        Clock.SetActive(true);
    }
   public void OnMouseDrag()
    {
        holdTimer += Time.deltaTime;
        ClockBlocker.transform.DOMove(new Vector3(ClockBlocker.transform.position.x, ClockBlocker.transform.position.y -1, 0), TimeRequiered[card.card_HealId]);
            // Check if the hold time has reached the required duration and the action hasn't run yet
            if (holdTimer >= TimeRequiered[card.card_HealId] && healed == false)
            {
                // Execute your action here
               //card.gameObject.SetActive(false);
               PlayerHealth playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerHealth>();
               playerCreator.Health += HealValuer[card.card_HealId];
               playerCreator.playerMovement.CanvasHead.slider.value = playerCreator.Health;
               Destroy(card.gameObject);
               StartCoroutine(playerCreator.playerMovement._hand. RemoveCard(card));
               Debug.Log("~~~~HEAL~~~");
               healed = true;
               Clock.SetActive(false);
               
            }
    }
    public void OnMouseUp()
    {
        holdTimer = 0.0f;;
        healed = false;
        Clock.SetActive(false);
    }
}
