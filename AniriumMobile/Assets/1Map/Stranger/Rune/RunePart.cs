using UnityEngine;

public class RunePart : MonoBehaviour
{
    public bool IsActivated { get; private set; }
    public int orderIndex;   // назначается генератором

    public void Activate()
    {
        if (IsActivated) return;
        IsActivated = true;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color tempColor = Color.green;
            tempColor.a = 0.04f;
            sr.color = tempColor;
        }
        
    }

    public void Deactivate()
    {
        IsActivated = false;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color tempColor = Color.grey;
            tempColor.a = 0.03f;
            sr.color = tempColor;
        }   // исходный цвет точки
    }
}



