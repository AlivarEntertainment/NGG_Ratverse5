using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SetUpScrool : MonoBehaviour
{
    public Image ScrollBG;
    public int MinigameId;
    public Image ScrollFilling;
    public OpenScroll openScroll;
    public void SetUp(MinigameData minigameData, OpenScroll open)
    {
        ScrollBG.sprite = minigameData.ScrollBackgroungImage;
        ScrollFilling.sprite = minigameData.MinigameImage;
        MinigameId = minigameData.MinigameID;
        openScroll = open;
    }
    public void OnStartMinigameClick()
    {   
        Debug.Log("Start");
        openScroll.startMinigame.EnterButtonable();
        openScroll.ScrollObj.SetActive(false);
    }
    public void OnSurrender()
    {   
        Debug.Log("Surrender");
        openScroll.OnSurrenderScroll();
    }
}
