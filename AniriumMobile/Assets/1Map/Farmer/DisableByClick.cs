using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableByClick : MonoBehaviour
{
   public GameObject WhatDisable;
   public GameObject WhatActive;
   public void OnMouseDown()
    {
        WhatActive.SetActive(true);
        WhatDisable.SetActive(false);
    }
}
