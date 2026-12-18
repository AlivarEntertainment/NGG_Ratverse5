using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Splines;

public class Hand : MonoBehaviour
{
    [SerializeField] private SplineContainer _splineContainer;
    public /*readonly*/ List<Card> _cards = new();
    private float _slideDuration = 0.25f;
    public float _maxCards = 10f;
    public Vector3 splinePosition;
    public Transform CardClosePos;
    public Vector3 Finalo;
    public DeckLayer deckLayer;
    
    public bool IsOpen;
    public TestSystem testSystem;

    [Header("Buttons")]
    public UIControlls uIControlls;
    public GameObject DeckBut;
    public GameObject MoveBut;
    public void OpenDeck()
    {   
        if(IsOpen)
        {
            Debug.Log("BAAAAAAAAAAAAAAAAD");
            uIControlls.FixHand();
        }
        else
        {
            uIControlls.JoystickFix.gameObject.SetActive(false);
            IsOpen = true;
            DeckBut.gameObject.transform.DOScale(DeckBut.gameObject.transform.localScale.x * 1.3f, 0.5f);
            MoveBut.gameObject.transform.DOScale(MoveBut.gameObject.transform.localScale.x / 1.3f, 0.5f);
            StartCoroutine(UpdateCardPositions());
            uIControlls.FixHand();
        }
       
        /*if(IsOpen)
        {
            StartCoroutine(CloseCardDeck());
            IsOpen = false;
        }
        else
        {
            StartCoroutine(UpdateCardPositions());
            IsOpen = true;
        }*/
    }
    public void OpenMovement()
    {   
        StopAllCoroutines();
        if(IsOpen)
        {   
            uIControlls.JoystickFix.gameObject.SetActive(true);
            IsOpen = false;
            DeckBut.gameObject.transform.DOScale(DeckBut.gameObject.transform.localScale.x / 1.3f, 0.5f);
            MoveBut.gameObject.transform.DOScale(MoveBut.gameObject.transform.localScale.x * 1.3f, 0.5f);
            StartCoroutine(CloseCardDeck());
            uIControlls.FixHand();
            
        }
        else
        {
            Debug.Log("BAAAAAAAAAAAAAAAAD");
            uIControlls.FixHand();
        }
        
    }
    public IEnumerator AddCard(Card card)
    {
        _cards.Add(card);
        card.hand = this;
        if(IsOpen)
        {
             yield return UpdateCardPositions();
        }
        else
        {
            yield return CloseCardDeck();
        }
    }
    public IEnumerator RemoveCard(Card card)
    {
        _cards.Remove(card);
        card.hand = this;
        yield return UpdateCardPositions();
    }
    public IEnumerator UpdateCardPositions()
    {
        Debug.Log("Updated");
        if(_cards.Count == 0) yield break;
        float cardSpacing = 1f / _maxCards;
        float firstCardPosition = 0.5f - (_cards.Count - 1) * cardSpacing / 2;
        Debug.Log(firstCardPosition);
        Spline spline = _splineContainer.Spline;
        for(int i = 0; i < _cards.Count; i++)
        {
            float pos = firstCardPosition + i * cardSpacing;
            splinePosition = spline.EvaluatePosition(pos);
            Vector3 forward = spline.EvaluateTangent(pos);
            Vector3 up = spline.EvaluateUpVector(pos);
            Debug.Log(pos);
            Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(-up, forward).normalized, up);
            splinePosition.z = -15f;
            Finalo = splinePosition + transform.position + 0.01f * i * Vector3.back;
            _cards[i].transform.DOMove(splinePosition + transform.position + 0.01f * i * Vector3.back, _slideDuration);
            _cards[i].transform.DORotate(rotation.eulerAngles, _slideDuration);
        }
        yield return new WaitForSeconds(_slideDuration);
    }
    public IEnumerator CloseCardDeck()
    {   
        if(_cards.Count == 0) yield break;
        for(int i = 0; i < _cards.Count - 1; i++)
        {
            //float pos = firstCardPosition + i * cardSpacing;
            //splinePosition = spline.EvaluatePosition(pos);
            //Vector3 forward = spline.EvaluateTangent(pos);
            //Vector3 up = spline.EvaluateUpVector(pos);
            //Debug.Log(pos);
            //Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(-up, forward).normalized, up);
            //splinePosition.z = -15f;
            //Finalo = splinePosition + transform.position + 0.01f * i * Vector3.back;
            Finalo = new Vector3(CardClosePos.position.x, CardClosePos.position.y, CardClosePos.position.z);
            _cards[i].transform.DOMove(Finalo, _slideDuration);
            _cards[i].transform.DORotate(Vector3.zero, _slideDuration);
        }
        Finalo = new Vector3(CardClosePos.position.x + 0.1f, CardClosePos.position.y - 0.1f, CardClosePos.position.z + 1);
        Vector3 q = _cards[_cards.Count - 1].gameObject.transform.rotation * new Vector3(0, 0, -10);
        //gameObject.transform.DORotate(q, 5). SetLoops(-1);
        _cards[_cards.Count - 1].transform.DOMove(Finalo, _slideDuration * 3);
        _cards[_cards.Count - 1].transform.DORotate(q, _slideDuration);
        _cards[_cards.Count - 1].Sorter.sortingOrder += 10;
        yield return new WaitForSeconds(_slideDuration);
    }
   /* public void ResetTaker()
    {   
        Debug.Log("ResetHand");
        ItemTaker taker = GameObject.Find("~~TAKER--Bonfire~~(0)").GetComponent<ItemTaker>();
        //taker.Clearing();       
    }*/
}
