using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutLevel : MonoBehaviour
{
    public GameObject[] NailsBellow;
    public int CutGooder;
    public ScissorsController Scissors;
    public bool IsBest;
    public GameObject French;
    public void OnTriggerEnter2D(Collider2D ScissorsOther)
    {
        if(ScissorsOther.gameObject.name == "ScissorsCutter")
        {
            Scissors.TottalScore += CutGooder;
            Scissors.UpdateText();
            for(int i = 0; i < NailsBellow.Length; i++)
            {
                Destroy(NailsBellow[i]);
                
            }
            if(IsBest)
            {
                French.SetActive(true);
            }
        }
    }
}
