using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ShopManager : MonoBehaviour
{
    public ShopCard[] ShopCards;
    public int[] CardsPrice;
    public CardData[] CardsData;

    public void Awake()
    {   
        for(int c = 0; c < ShopCards.Length; c++)
        {   
            int RandomValue = Random.Range(0, CardsData.Length);
            ShopCards[c].Setup(CardsData[RandomValue], CardsPrice[RandomValue]);
        }
        
    }

}
