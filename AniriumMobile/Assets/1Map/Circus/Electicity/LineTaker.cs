using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineTaker : MonoBehaviour
{   
    public Transform linePos;
    public int ColorReciver;
    public SpriteRenderer spriteRenderer1;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ball")
        {
            MoveLine moveLine = other.gameObject.GetComponent<MoveLine>();
            if(moveLine.Color == ColorReciver)
            {
                moveLine.lineRenderer.SetPosition(1, linePos.position);
                moveLine.Finish = true;
            }
        }
    }
}
