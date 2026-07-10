using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorGiver : MonoBehaviour
{
    public MoveLine[] moveLines;
    public LineTaker[] lineTakers;
    public Color[] colors;

    public void Start()
    {
        reshuffleLiners(moveLines);
        reshuffleTakers(lineTakers);
        GiveValues();
    }
    void reshuffleLiners(MoveLine[] moveLines1)
    {
        // Knuth shuffle algorithm :: courtesy of Wikipedia :)
        for (int t = 0; t < moveLines1.Length; t++ )
        {
            MoveLine tmp = moveLines1[t];
            int r = Random.Range(t, moveLines1.Length);
            moveLines1[t] = moveLines1[r];
            moveLines1[r] = tmp;
        }
    }
    void reshuffleTakers(LineTaker[] takers)
    {
        for (int t = 0; t < takers.Length; t++ )
        {
            LineTaker tmp = takers[t];
            int r = Random.Range(t, takers.Length);
            takers[t] = takers[r];
            takers[r] = tmp;
        }
    }
    void GiveValues()
    {
        for(int i = 0; i < moveLines.Length; i++)
        {
            moveLines[i].Color = i;
            lineTakers[i].ColorReciver = i;
            moveLines[i].spriteRenderer.color = colors[i];
            moveLines[i].lineRenderer.startColor = colors[i];
            moveLines[i].lineRenderer.endColor = colors[i];
            lineTakers[i].spriteRenderer1.color = colors[i];
        }
    }
}
