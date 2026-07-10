using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebcamOpenUI : MonoBehaviour
{   
    public GameObject PhotoUI;
    public void OnEnable()
    {
        PhotoUI.SetActive(true);
    }
    public void OnDisable()
    {
        PhotoUI.SetActive(false);
    }
}
