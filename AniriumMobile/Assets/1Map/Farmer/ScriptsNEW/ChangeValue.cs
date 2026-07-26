using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
public class ChangeValue : MonoBehaviour
{
    public TextMeshPro AmountText;
    public int ButtonValue;
    public void OnMouseDown()
    {
        int TextValue = int.Parse(AmountText.text);
        TextValue += ButtonValue;
        AmountText.text = TextValue.ToString();
    }
}
