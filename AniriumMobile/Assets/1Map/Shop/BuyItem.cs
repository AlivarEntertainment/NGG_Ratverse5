using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using System;
using DG.Tweening;
public class BuyItem : MonoBehaviour
{
    //public UIControlls UIManager;
    public PlayerMovement playerMovement;
    public ShopCard card;
    public int CurrentMoney;
    public Card CardPrefab;
    private float _growDuration = 0.5f;
    private float _finalCardScale = 0.75f;
    public void Start()
    {
        card = this.transform.parent.transform.parent.GetComponent<ShopCard>();
    }
    public void OnMouseDown()
    {   
        Debug.Log("Mouse");
        card = this.transform.parent.transform.parent.GetComponent<ShopCard>();
        playerMovement = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        CurrentMoney = playerMovement.CanvasHead.CoinCount;
        if(CurrentMoney >= Convert.ToInt32(card.PriceText.text))
        {
            Debug.Log("Good");
            Card NewCard = Instantiate(CardPrefab);
            GameObject cardObj = NewCard.gameObject;
            GameObject Parent = playerMovement._hand.testSystem.deckLayer.gameObject;
            cardObj.transform.SetParent(Parent.transform);
            playerMovement._hand.testSystem.deckLayer.CardsInDeck.Add(NewCard);
            NewCard.transform.localScale = Vector2.zero;
            NewCard.transform.DOScale(Vector2.one * _finalCardScale, _growDuration);

            NewCard.Setup(card._data, null);
            
            StartCoroutine(playerMovement._hand.AddCard(NewCard));
            
            CurrentMoney -= card.Price;
            playerMovement.CanvasHead.CoinCount =CurrentMoney;
            playerMovement.CanvasHead.CoinText.text = CurrentMoney.ToString();
        }
        else
        {
            Debug.Log("Bad");
        }
    }
}
