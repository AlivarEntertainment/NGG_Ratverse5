using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClownAnimations : MonoBehaviour
{
    public Animator animator;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            animator.SetTrigger("Enter");
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            animator.SetTrigger("Exit");
        }
    }
}
