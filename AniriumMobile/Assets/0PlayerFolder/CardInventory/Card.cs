using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;
using Mirror;
public class Card : NetworkBehaviour
{   
   
    public GameObject PlayerObj;
    [Header("CardBase")]
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _description;
    [SerializeField] private SpriteRenderer _imageSR;
    [SerializeField] private SpriteRenderer _background;
    [SerializeField] private GameObject _original;
    [SerializeField]public Hand hand;
    [SerializeField]private CardData _data;
    public int card_CurrendID;
    public int card_HealId = -5;

    [Space]
    [Header("CardBase + Кидабельные карты")]
    public GameObject _useButton;
    [SerializeField] private SpriteRenderer _filler;
    public Sprite[] CardBg;

    //public SortingGroup group;

    [Space]
    [Header("Card Layering")]
    [SerializeField] private int CurrentLayer;
    public SortingGroup Sorter;

    [Space]
    [Header("~~~Состоние карты~~~")]
    public bool InChangePos; //isGood2Change
    public bool InStayPos;
    public bool InQuesterPos;
    public bool selfStateDragging;
    [SerializeField]private static bool _isAnyCardBeingDragged;

    private Vector3 _dragStartPosition;
    private Quaternion _dragStartRotation;
    private float DropZone;
    private GameObject SelfObject;
    

    [Space]
    [Header("InteractionTypes")]
    [SerializeField]private ItemTaker itemTaker;
    [SerializeField]private QuestTaker questTaker;
    Vector3 StartDragRotation;

    [Header("Potions")]
    public bool IsPotion;

    //Мышан лучая систр в мире
    public void Setup(CardData data, GameObject Original)
    {   
        _filler.sprite = CardBg[0];
        _data = data;
        _title.text = data.Title;
        _description.text = data.Description;
        _imageSR.sprite = data.Image;
        Sorter = this.gameObject.GetComponent<SortingGroup>();
        _original = Original;
        card_CurrendID = data.CardId[0];
        if(data.IsThowable == true)
        {
             _filler.sprite = CardBg[1];
             _useButton.SetActive(true);
             card_HealId = data.CardId[1];
        }
        IsPotion = data.IsPotionnn;
    }
    public void Start()
    {
        SelfObject = this.gameObject;
        PlayerObj = NetworkClient.localPlayer.gameObject;
    }
    private void OnMouseEnter()
    {
        CurrentLayer = Sorter.sortingOrder;
        Sorter.sortingOrder = CurrentLayer + 10;
       // _dragStartPosition = transform.position;
        //_dragStartRotation = transform.rotation;
        
    }
    private void OnMouseExit()
    {
       Sorter.sortingOrder = CurrentLayer;
    }
    private void OnMouseDown()
    {
        //Debug.Log("OnMouseDown" + _data.Title);
        StartDragRotation = transform.rotation.eulerAngles;
        Vector3 q = this.gameObject.transform.rotation * new Vector3(5, -5, 5);
        transform.DORotate(q, 1);
        if(_isAnyCardBeingDragged) return;
        Sorter.sortingOrder = 99;
        _isAnyCardBeingDragged = true;
        _dragStartPosition = transform.position;
        _dragStartRotation = transform.rotation;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        transform.DOScale(Vector2.one * 0.5f, 0.25f);
        selfStateDragging = true;
        //transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
    private void OnMouseDrag()
    {   
        //transform.rotation = Quaternion.Euler(0, 0, 0);
        //transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if(_dragStartPosition.x == 0 && _dragStartPosition.y == 0) return;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 1f;
        transform.position = mousePos;
        if(!InChangePos && !InQuesterPos && !InStayPos)
        {
            _background.color = Color.blue;
        }
    }
    private void OnMouseUp()
    {   
        Camera cam = Camera.main;
        //Vector3 topCenterWorld = cam.ScreenToWorldPoint(new Vector3(Screen.width / 2f, Screen.height, cam.nearClipPlane));
        
        if(card_CurrendID >= 7)
        {
            //DropAndCreate();
            DropZone = PlayerObj.transform.position.y - 3f;
            Debug.Log("Potion");
        }
        else if(card_CurrendID < 7)
        {
            DropZone = PlayerObj.transform.position.y + 1f;
            Debug.Log(" NOT Potion");
        }
        if(InChangePos)
        {
            Setup(_data.nextState, null);
            transform.position = _dragStartPosition;
            transform.rotation = _dragStartRotation;
            _isAnyCardBeingDragged = false;
        }
        else if(InStayPos)
        {   
            StartCoroutine(hand.RemoveCard(this));
            hand.deckLayer.CardsInDeck.Remove(this);
            DropInTaker();
            //Destroy(this.gameObject);
            //itemTaker.
        }
        else if(InQuesterPos)
        {   
            StartCoroutine(hand.RemoveCard(this));
            hand.deckLayer.CardsInDeck.Remove(this);
            DropInQuest();
            //Destroy(this.gameObject);
            //itemTaker.
        }
        else //if(!InStayPos && !InChangePos && !InQuesterPos)
        {   
            Debug.Log("EvryBad");
            if(!IsPotion)
            {
                if(transform.position.y > DropZone && InStayPos == false)
                {   
                
                    StartCoroutine(hand.RemoveCard(this));
                    hand.deckLayer.CardsInDeck.Remove(this);
                    DropAndCreate();
                    //hand.UpdateCardPositions();
                    Destroy(this.gameObject);
                }
                if(transform.position.y < DropZone)
                {      
                    transform.position = _dragStartPosition;
                    transform.rotation = _dragStartRotation;
                    _isAnyCardBeingDragged = false;
                }
            }
            else
            {
                
            
                Vector2 potionPosition = transform.position;
                Vector2 playerPosition = PlayerObj.transform.position;

                PlayerMovement playerCreator =
                    NetworkClient.localPlayer.GetComponent<PlayerMovement>();

                WallSpawner wallSpawner =
                    playerCreator.createFromPlayer.GetComponent<WallSpawner>();

                if (wallSpawner != null)
                {
                    wallSpawner.CmdSpawnWall(potionPosition, playerPosition);

                    StartCoroutine(hand.RemoveCard(this));
                    hand.deckLayer.CardsInDeck.Remove(this);

                    Destroy(gameObject);
                }
                else
                {
                    Debug.LogError("WallSpawner not found!");
                }
            

            }
        }
        //Debug.Log(DropZone);
        transform.DOScale(Vector2.one * 0.75f, 0.25f);
        transform.DORotate(StartDragRotation, 1);
        //Vector3 q = this.gameObject.transform.rotation * new Vector3(5, 0, 0);
        _isAnyCardBeingDragged = false;
        selfStateDragging = false;
    }
    public void DropInTaker()
    {   
        int currentId = 0;
        for(int i = 0; i < hand.testSystem.Items.Count; i++)
        {   
            //Проверка, какую именно карту держит игрок
            if(hand.testSystem.deckData[i].Title == _title.text)
            {
                currentId = i;
                //Debug.Log(i);
            }
        }
        PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        playerCreator.SpawnInTaker(currentId, itemTaker.gameObject);
        Destroy(this.gameObject, 1f);
    }
        //Есть ли первый предмет в taker
        /*if(itemTaker.FirstItem == null || itemTaker.FirstItem.gameObject.activeSelf == false)
        {   
            PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
            playerCreator.SpawnInTaker(currentId, itemTaker.gameObject);

            Destroy(this.gameObject, 1f);
        }
        else  //Первый предмет в taker уже есть, а второго нет
        {   
            if(itemTaker.FirstItem != null && (itemTaker.SecondItem == null || itemTaker.SecondCard.gameObject.activeSelf == false)
            Debug.Log("TSECOOOOND");
            //GameObject SpawnedObj = Instantiate(hand.testSystem.Items[currentId], itemTaker.ItemPos.position, Quaternion.identity);
            //sItem SpawnedItem = SpawnedObj.GetComponent<Item>();
            //itemTaker.SecondItem = SpawnedObj.GetComponent<Item>();
            //itemTaker.MultiplyItems(SelfObject);
            //itemTaker.GettedCardSecond = SelfObject;
             PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
            playerCreator.SpawnInTaker(currentId, itemTaker.gameObject);
            this.gameObject.SetActive(false);
            Destroy(gameObject, 0.6f);
            Debug.Log("DropInTaker___NowDestoy");
        }*/
        /*else if(itemTaker.FirstItem != null && itemTaker.SecondItem == null)
        {   
            Debug.Log("TSECOOOOND");
            GameObject SpawnedObj = Instantiate(hand.testSystem.Items[currentId], itemTaker.ItemPos.position, Quaternion.identity);
            //sItem SpawnedItem = SpawnedObj.GetComponent<Item>();
            itemTaker.SecondItem = SpawnedObj.GetComponent<Item>();
            itemTaker.MultiplyItems(SelfObject);
            //itemTaker.GettedCardSecond = SelfObject;
            this.gameObject.SetActive(false);
            Destroy(gameObject, 0.6f);
            Debug.Log("DropInTaker___NowDestoy");
            //Destroy(this.gameObject);
        }
        else if(itemTaker.FirstItem != null || itemTaker.SecondItem != null || itemTaker.FirstItem.gameObject.activeSelf == false || itemTaker.SecondItem.gameObject.activeSelf == false)
        {   
            Debug.Log("THIRD_3333");
            DropAndCreate();
            Destroy(this.gameObject);
        }*/
        //Destroy(this.gameObject);
    public void DropAndCreate()
    {   
        if(_original != null)
        {
            ActiveSpawnedCard();
        }
        else
        {   
            int currentId = 0;
            for(int i = 0; i < hand.testSystem.Items.Count; i++)
            {
                if(hand.testSystem.deckData[i].Title == _title.text)
                {
                    currentId = i;
                    PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
                    playerCreator.SpawnCard(currentId, this.GetComponent<Card>());
                    //Debug.Log(i);
                }
            }
        }
        Destroy(this.gameObject);
    }
    private void ActiveSpawnedCard()
    {   
        PlayerMovement playerCreator = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        Vector3 SpawnPos = new Vector3(hand.transform.position.x + 1, hand.transform.position.y + 7, 0);
    
        playerCreator.DropInactive(_original, SpawnPos);
    }


    public void DropInQuest()
    {   
        for(int p = 0; p < questTaker.TargetItems.Length; p++)
        {
            if(_title.text == questTaker.TargetItems[p])
            {
                Debug.Log("$$$__QUEST-COMPLITED____$$$");
                questTaker.OnGetItem(p);
                Destroy(this.gameObject);
            }
            else
            {
                DropAndCreate();
                Destroy(this.gameObject);
            }
        }
        //questTaker.OnGetItem();
        //Destroy(this.gameObject);
    }
    public void OnTriggerStay2D(Collider2D other)
    {
        if(selfStateDragging == true)
        {   
            if(other.gameObject.tag == "CardImprover")
            {
                Debug.Log("###___DROPED_IN_IMPROVER___###");
                if(_title.text == "Ведро")
                {
                    Debug.Log("Water 2");
                    InChangePos = true;
                    _background.color = Color.green;
                }
                if(_title.text == "Удочка")
                {
                    if(other.gameObject.GetComponent<FisingSpot>() != null)
                    {
                        other.gameObject.GetComponent<FisingSpot>().CanStartFishing();
                    }
                }
            }
            if(other.gameObject.tag == "ItemTaker")
            {   
                itemTaker = other.gameObject.GetComponent<ItemTaker>();
                Debug.Log("###___DROPED_IN_TAKER___###");
                for(int z = 0; z < itemTaker.ArrayNames1.Length; z++)
                {
                    if(_title.text == itemTaker.ArrayNames1[z])
                    {
                        itemTaker.hand = hand;
                        InStayPos = true;
                        _background.color = Color.green;
                    }
                }
                
            }
            if(other.gameObject.tag == "QuestTaker")
            {   
                Debug.Log("###___DROPED_IN_TESTER___###");
                questTaker = other.gameObject.GetComponent<QuestTaker>();
                InQuesterPos = true;
                _background.color = Color.green;
            }
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {   
        if(other.gameObject.tag == "CardImprover")
        {
            InChangePos = false;
        }
        if(other.gameObject.tag == "ItemTaker")
        {
            InStayPos = false;
        }
        if(other.gameObject.tag == "QuestTaker")
        {   
            InQuesterPos = false;
        }
        if(selfStateDragging == false)
        {
            _background.color = Color.black;
        }
        else
        {
            _background.color = Color.blue;
        }

    }
    IEnumerator SelfDestroy()
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(gameObject);
    }
}
