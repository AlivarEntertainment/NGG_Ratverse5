using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLine : MonoBehaviour
{   
    public Vector2 StartPos;
    public Transform StartTrans;
    public LineRenderer lineRenderer;
    public bool Finish;
    public int Color;
    public SpriteRenderer spriteRenderer;
    public void Start()
    {
        StartPos = transform.position;
        Vector2 ZeroPoint = new Vector2(transform.position.x - 0.7f, transform.position.y);
        lineRenderer.SetPosition(0, ZeroPoint);
        lineRenderer.SetPosition(1, StartPos);
    }
    private void OnMouseDrag()
    {   
        //transform.rotation = Quaternion.Euler(0, 0, 0);
        //transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //if(_dragStartPosition.x == 0 && _dragStartPosition.y == 0) return;
        if (Finish) return;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        this.transform.position = mousePos;
        lineRenderer.SetPosition(1, this.transform.position);
        
       
    }
    public void OnMouseUp()
    {   
         if (Finish) return;
        lineRenderer.SetPosition(1, StartPos);
        this.transform.position = StartTrans.position;;
    }

   /* public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Target")
        {
            Finish = true;
        }
    }*/
}
