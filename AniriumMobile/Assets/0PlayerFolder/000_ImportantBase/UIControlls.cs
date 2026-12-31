using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIControlls : MonoBehaviour
{
    public DynamicJoystick JoystickFix;
    public TextMeshProUGUI CoinText;
    public int CoinCount;
    public Hand hand;
    public GameObject CameraObj;
    public string Player_Name;
    public int SelectedData;
    public string[] KringeNames;
    public TextMeshProUGUI accelaretionText;
    public Slider slider;
    public void Awake()
    {   
        Player_Name = ConnectionData.Instance.PlayerName;
        if(Player_Name.Length > 2)
        {
            Player_Name = ConnectionData.Instance.PlayerName;
        }
        else 
        {
            Player_Name = KringeNames[Random.Range(0, KringeNames.Length - 1)];
        }
    }    
        
    public void UpdateCoins()
    {
        CoinText.text = CoinCount.ToString();
        hand.gameObject.SetActive(true);
    }
    public void FixHand()
    {
         hand.gameObject.SetActive(true);
    }
}
