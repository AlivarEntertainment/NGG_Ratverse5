using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Vagabond : MonoBehaviour
{   
    [Header("Setup")]
    public VagabondData[] datas;
    public QuestTaker questTaker;
    public SpriteRenderer TargetItemRenderer;
    public TextMeshPro Reward_Item_Text;
    public TextMeshPro Reward_MINIGAME_Text;
    public EnterBabaYaga enterBaba;
    public VagabondMiinigame miinigame;
    public int RandomData;
    public void Start()
    {
        SetUpVagabond();
    }

    public void SetUpVagabond()
    {   
        RandomData = Random.Range(0, datas.Length);
        VagabondData SelectedData = datas[RandomData];

        questTaker.TargetPrice[0] = SelectedData.Object_Reward;
        questTaker.TargetPrice[1] = SelectedData.Minigame_Reward;
        questTaker.TargetItems[0] = SelectedData.TargetObject;

        Reward_Item_Text.text = SelectedData.Object_Reward.ToString();
        Reward_MINIGAME_Text.text = SelectedData.Minigame_Reward.ToString();
        TargetItemRenderer.sprite = SelectedData.ImageV;

        Vector3 MinigamePos = new Vector3(transform.position.x, transform.position.y, -4);
        GameObject CreatedMinigame = Instantiate(SelectedData.Minigame, MinigamePos, Quaternion.identity, this.gameObject.transform);
        enterBaba.MiniGame = CreatedMinigame;
        enterBaba.questTaker = this.questTaker;

        miinigame = CreatedMinigame.GetComponent<VagabondMiinigame>();
        miinigame.stopElectro.enterBabaYaga = enterBaba;
        miinigame.stopElectro.questTaker = this.questTaker;

        CreatedMinigame.SetActive(false);
    }
}
