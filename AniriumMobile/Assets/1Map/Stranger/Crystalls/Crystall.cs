using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crystall : MonoBehaviour
{
    public Animator animator;
    public CrystallManger manager;
    public int OrderSelf;
    public int FakeID;
    public void OnMouseDown()
    {   
        if(manager.Order[manager.CurrentInOrder] == FakeID)
        {
            animator.SetTrigger("Show");
            manager.CurrentInOrder++;
        }
        else
        {
            animator.SetTrigger("Wrong");
        }
        
    }
}
