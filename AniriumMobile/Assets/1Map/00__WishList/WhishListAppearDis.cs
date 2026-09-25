using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhishListAppearDis : MonoBehaviour
{
     public GameObject CloudObj;
     public GameObject Wish;
     public Animator CloudAnim;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            CloudObj.SetActive(true);
            StartCoroutine(EnableWish());
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            CloudAnim.SetTrigger("Off");
            Wish.SetActive(false);
            StartCoroutine(CloudDisable());
        }
    }
    IEnumerator CloudDisable()
    {
        yield return new WaitForSeconds(0.4f);
        CloudObj.SetActive(false);
    }
    IEnumerator EnableWish()
    {
         yield return new WaitForSeconds(0.3f);
        Wish.SetActive(true);
    }
}
