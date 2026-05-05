using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;
using Mirror;
public class ShopCard : MonoBehaviour
{
    [Header("CardBase")]
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _description;
    [SerializeField] public TMP_Text PriceText;
    //public int Price;
    [SerializeField] private SpriteRenderer _imageSR;
    [SerializeField] private SpriteRenderer _background;
    [SerializeField]public CardData _data;
    //public Card Original;
    public TestSystem testSystem;
    public int Price;

    public void Setup(CardData data, int ThisPrice)
    {
        _data = data;
        _title.text = data.Title;
        _description.text = data.Description;
        _imageSR.sprite = data.Image;
        Price = ThisPrice;
        PriceText.text = Price.ToString();
        //Original = testSystem.deckData[]
        //orter = this.gameObject.GetComponent<SortingGroup>();
    }


}
