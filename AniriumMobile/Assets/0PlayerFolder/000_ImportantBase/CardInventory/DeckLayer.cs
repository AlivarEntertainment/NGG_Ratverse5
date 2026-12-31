using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public class DeckLayer : MonoBehaviour
{
    //public Card[] CardsInDeck;
    public List<Card> CardsInDeck = new List<Card>();
    public void ChangeLayering()
    {
        for(int i = 0; i < CardsInDeck.Count; i++)
        {
            int TargetLayer = Mathf.Abs((int)Math.Round(CardsInDeck[i].gameObject.transform.localPosition.x));
            //Debug.Log("CardID " + i + " TargetLayer " + TargetLayer + " Cards count " + CardsInDeck.Count);
            CardsInDeck[i].gameObject.GetComponent<SortingGroup>().sortingOrder = CardsInDeck.Count - TargetLayer;
        }
    }

}
