using System.Collections.Generic;
using UnityEngine;

public class RuneGenerator : MonoBehaviour
{
    [Header("Текущая руна")]
    [Range(0, 6)]
    public int runeIndex = 0;
    public float scaleFactor = 1.5f;

    [Header("Контрольные точки")]
    public GameObject runePartPrefab;
    public float colliderSpacing = 0.15f;
    public float colliderRadius = 0.25f;

    [Header("Визуализация")]
    public float lineWidth = 0.08f;
    public Color lineColor = new Color(1f, 1f, 1f, 0.3f);

    private List<List<Vector2[]>> allRunes;
    private RunePart[] activeParts;

    private void Start()
    {
        InitializeRunes();
        runeIndex = Random.Range(0, 6);
        GenerateRune(runeIndex);
        // Уведомляем DrawManager, что руна создана
        NotifyDrawManager();
    }

    void InitializeRunes()
    {
        allRunes = new List<List<Vector2[]>>
        {
            // 0 – Альгиз
            new List<Vector2[]> {
                new Vector2[] { new(0, 1.5f), new(0, -1.5f) },
                new Vector2[] { new(0, 0.4f), new(0.8f, -0.3f) },
                new Vector2[] { new(0, -0.4f), new(-0.8f, -1.1f) }
            },
            // 1 – Феху
            new List<Vector2[]> {
                new Vector2[] { new(-0.5f, 1.5f), new(0.5f, 1.5f) },
                new Vector2[] { new(-0.5f, 1.5f), new(-0.5f, 0.2f) },
                new Vector2[] { new(0.5f, 1.5f), new(0.5f, -0.2f) },
                new Vector2[] { new(-0.5f, 0.2f), new(0.5f, -0.2f) }
            },
            // 2 – Уруз
            new List<Vector2[]> {
                new Vector2[] { new(-0.6f, 1.5f), new(-0.6f, -1.5f) },
                new Vector2[] { new(-0.6f, 1.5f), new(0.6f, -0.8f) }
            },
            // 3 – Турисаз
            new List<Vector2[]> {
                new Vector2[] { new(0, 1.5f), new(0, -1.5f) },
                new Vector2[] { new(-0.8f, 0.5f), new(0, 1.5f) },
                new Vector2[] { new(0.8f, 0.5f), new(0, 1.5f) }
            },
            // 4 – Ансуз
            new List<Vector2[]> {
                new Vector2[] { new(-0.5f, -1.5f), new(0.5f, -1.5f) },
                new Vector2[] { new(-0.5f, -1.5f), new(-0.5f, 0.5f) },
                new Vector2[] { new(0.5f, -1.5f), new(0.5f, 0.5f) },
                new Vector2[] { new(-0.5f, 0.5f), new(0.2f, 1.5f) },
                new Vector2[] { new(0.5f, 0.5f), new(-0.2f, 1.5f) }
            },
            // 5 – Райдо
            new List<Vector2[]> {
                new Vector2[] { new(-0.5f, 1.5f), new(0.5f, 1.5f) },
                new Vector2[] { new(-0.5f, 1.5f), new(-0.5f, -1.5f) },
                new Vector2[] { new(0.5f, 1.5f), new(0.5f, -1.5f) },
                new Vector2[] { new(-0.5f, -1.5f), new(0.5f, -1.5f) },
                new Vector2[] { new(-0.5f, 0.8f), new(0.5f, -0.2f) }
            },
            // 6 – Кеназ
            new List<Vector2[]> {
                new Vector2[] { new(-0.3f, 1.5f), new(-0.3f, -1.5f) },
                new Vector2[] { new(-0.3f, 1.5f), new(0.7f, 1.5f) },
                new Vector2[] { new(0.7f, 0.5f), new(-0.3f, -0.5f) }
            }
        };
    }

    public void GenerateRune(int index)
    {
        runeIndex = Mathf.Clamp(index, 0, allRunes.Count - 1);
        ClearOldRune();

        var strokes = allRunes[runeIndex];
        int orderIndex = 0;
        var partsList = new List<RunePart>();

        foreach (var stroke in strokes)
        {
            Vector3[] scaledStroke = new Vector3[stroke.Length];
            for (int i = 0; i < stroke.Length; i++)
                scaledStroke[i] = (Vector2)stroke[i] * scaleFactor;

            DrawLine(scaledStroke);
            PlaceColliders(scaledStroke, ref orderIndex, partsList);
        }

        activeParts = partsList.ToArray();
        NotifyDrawManager(); // обновляем ссылки в DrawManager
    }

    void ClearOldRune()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }

    void DrawLine(Vector3[] positions)
    {
        GameObject lineObj = new GameObject("RuneLine");
        lineObj.transform.SetParent(transform, false);
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = positions.Length;
        lr.SetPositions(positions);
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.sortingOrder = 1;
    }

    void PlaceColliders(Vector3[] strokePoints, ref int orderIndex, List<RunePart> partsList)
    {
        for (int i = 0; i < strokePoints.Length - 1; i++)
        {
            Vector3 start = strokePoints[i];
            Vector3 end = strokePoints[i + 1];
            float segLength = Vector3.Distance(start, end);
            int steps = Mathf.CeilToInt(segLength / colliderSpacing);

            for (int j = 0; j <= steps; j++)
            {
                float t = j / (float)steps;
                Vector3 pos = Vector3.Lerp(start, end, t);

                GameObject partObj = Instantiate(runePartPrefab, transform);
                partObj.transform.localPosition = pos;
                var part = partObj.GetComponent<RunePart>();
                part.orderIndex = orderIndex++;
                part.Deactivate();
                partsList.Add(part);

                var col = partObj.GetComponent<CircleCollider2D>();
                if (col) col.radius = colliderRadius;
            }
        }
    }

    public void ResetProgress()
    {
        if (activeParts == null) return;
        foreach (var p in activeParts)
            p.Deactivate();
    }

    public void SwitchToRune(int index)
    {
        GenerateRune(index);
    }

    void NotifyDrawManager()
    {
        var dm = FindObjectOfType<DrawManager>();
        if (dm) dm.CacheRuneParts();
    }
}