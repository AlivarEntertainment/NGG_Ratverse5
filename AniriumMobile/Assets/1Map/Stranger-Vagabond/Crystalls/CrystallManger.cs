using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using System;
public class CrystallManger : MonoBehaviour
{
    public List<Crystall> Crystals = new List<Crystall>();
    public List<Crystall> CrystalsStatic = new List<Crystall>();
    public List<int> Order = new List<int>();
    public int CurrentInOrder = 0;
    public void Start()
    {
       StartCoroutine("ShowCoroutine");
    }
    IEnumerator ShowCoroutine()
    {   
        for(int i =0; i < 7; i++)
        {
            yield return new WaitForSeconds(1.5f);
            int rand = Random.Range(0, Crystals.Count -1);
            if(Crystals[rand] != null)
            {
                Crystals[rand].animator.SetTrigger("Show");
                Crystals[rand].manager = this;
                Crystals[rand] = null;
                Order.Add(rand);
            }
            else
            {
                while(Crystals[rand] == null)
                {
                    rand = Random.Range(0, Crystals.Count);
                }
                Crystals[rand].animator.SetTrigger("Show");
                Crystals[rand].manager = this;
                Crystals[rand] = null;
                Order.Add(rand);
            }
           
            //Crystals[Current].OrderSelf = i;
            //Crystals[Current].manager = this;
            
            
        }
        
    }
}
