using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestTaker : MonoBehaviour
{
    public string[] TargetItems;
    public int[] TargetPrice;
    //[SerializeField] private int QuestPrice;
    [SerializeField] private int BonusId;
    public GameObject[] AllQuests;
    public UIControlls canvasControls;

    public void OnGetItem(int gettedId)
    {   
        canvasControls.CoinCount += TargetPrice[gettedId];
        canvasControls.UpdateCoins();
        AllQuests[gettedId].SetActive(true);
        Debug.Log("QuestCompleted");
    }
    public void OnMinigameDone(int gettedId)
    {
        AllQuests[gettedId].SetActive(!AllQuests[gettedId].activeSelf);
        canvasControls.CoinCount += TargetPrice[gettedId];
        canvasControls.UpdateCoins();
    }
}
