using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class LobbyCard : MonoBehaviour
{   
    public RectTransform rectTransform;
    public Vector2 TargetPos;
    public Vector2 BasePos;
    public void Start()
    {
        TargetPos = new Vector2(transform.position.x, transform.position.y + 80);
        BasePos = new Vector2(transform.position.x, transform.position.y);
    }
    public void OnCardHighlight()
    {   
        this.transform.DOMove(TargetPos, 0.4f);
    }
    public void OnStopHiglight()
    {
        this.transform.DOMove(BasePos, 0.4f);
    }
}
