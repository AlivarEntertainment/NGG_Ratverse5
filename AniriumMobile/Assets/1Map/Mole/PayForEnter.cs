using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PayForEnter : MonoBehaviour
{   
    public UIControlls canvasControls;
    public GameObject[] ObjectToRemove;
    public int price;
    public Animator MoleAnim;

    public void OnMouseDown()
    {   
        if(canvasControls.CoinCount < price) return;
        for(int i =0; i<ObjectToRemove.Length; i++)
        {
            ObjectToRemove[i].SetActive(false);
        }
        canvasControls.CoinCount -= price;
        canvasControls.UpdateCoins();
        MoleAnim.SetTrigger("Run");
    }
}
