
using UnityEngine.Splines;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TestSystem : MonoBehaviour
{
    [SerializeField] private Hand hand;
    [SerializeField] private Card cardPrefab;
    [SerializeField] public List<CardData> deckData;
    [SerializeField] public List<GameObject> Items = new List<GameObject>();
    [SerializeField] private GameObject DeckParent;
    private float _growDuration = 0.5f;
    private float _finalCardScale = 0.75f;
    public DeckLayer deckLayer;


    private void Update()
    {
        /*if(Input.GetKeyDown(KeyCode.Space) && hand._cards.Count < 6)
        {
            Card card = CreateCard();
            StartCoroutine(hand.AddCard(card));
            StartCoroutine(ChangeLayering());
        }*/
    }
    public void AddCardByTester(int ItemId, GameObject _original)
    {
        if(hand._cards.Count < 6)
        {
            Card card = CreateCard(ItemId, _original);
            StartCoroutine(hand.AddCard(card));
            StartCoroutine(ChangeLayering());
        }
    }
    private Card CreateCard(int ItemId, GameObject _original)
    {
        Card card = Instantiate(cardPrefab);
        GameObject cardObj = card.gameObject;
        GameObject Parent = deckLayer.gameObject;
        cardObj.transform.SetParent(Parent.transform);
        deckLayer.CardsInDeck.Add(card);
        card.transform.localScale = Vector2.zero;
        card.transform.DOScale(Vector2.one * _finalCardScale, _growDuration);

        CardData data = deckData[ItemId];
        card.Setup(data, _original);
        
        return card;
    }
    IEnumerator ChangeLayering()
    {
        yield return new WaitForSeconds(1f);
        deckLayer.ChangeLayering();
    }
}
