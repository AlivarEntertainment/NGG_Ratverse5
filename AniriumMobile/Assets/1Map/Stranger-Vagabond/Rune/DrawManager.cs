using UnityEngine;

public class DrawManager : MonoBehaviour
{
    [Header("Префабы и камера")]
    public GameObject trailPrefab;
    public Camera mainCamera;

    [Header("Параметры рисования")]
    public float maxDrawDistance = 0.8f;      // макс. расстояние до ближайшей неактивной точки
    public float activationDistance = 0.4f;   // расстояние, с которого точка активируется

    [Header("Интерполяция движения")]
    public float minStepDistance = 0.1f;      // шаг между проверками, меньше = точнее

    [Header("UI победы")]
    public GameObject winPanel;

    private GameObject currentTrail;
    private bool isDrawing;
    private Vector2? lastDrawPosition;

    private RunePart[] allParts;
    private RuneGenerator runeGenerator;

    private void Start()
    {
        mainCamera = Camera.main;
        runeGenerator = FindObjectOfType<RuneGenerator>();
        if (winPanel) winPanel.SetActive(false);
    }

    // Вызывается из RuneGenerator после создания/смены руны
    public void CacheRuneParts()
    {
        allParts = FindObjectsOfType<RunePart>();
    }

    // Сброс прогресса (при переключении руны и т.п.)
    public void ResetDrawing()
    {
        runeGenerator?.ResetProgress();
        CacheRuneParts();
        if (winPanel) winPanel.SetActive(false);
        lastDrawPosition = null;
    }

    private void Update()
    {
        Vector2? drawPosition = null;

        // Ввод: касания или мышь
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            drawPosition = mainCamera.ScreenToWorldPoint(touch.position);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    StartDrawing(drawPosition.Value);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    StopDrawing();
                    break;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                drawPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                StartDrawing(drawPosition.Value);
            }
            else if (Input.GetMouseButton(0))
            {
                drawPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                StopDrawing();
            }
        }

        if (isDrawing && drawPosition.HasValue)
        {
            if (!IsWithinDrawZone(drawPosition.Value))
            {
                StopDrawing();
                return;
            }

            // Интерполяция между прошлым и текущим положением для точности
            if (lastDrawPosition.HasValue)
            {
                Vector2 prev = lastDrawPosition.Value;
                Vector2 curr = drawPosition.Value;
                float dist = Vector2.Distance(prev, curr);
                if (dist > 0.001f)
                {
                    int steps = Mathf.CeilToInt(dist / minStepDistance);
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = i / (float)steps;
                        Vector2 point = Vector2.Lerp(prev, curr, t);
                        CheckHit(point);
                    }
                }
            }
            else
            {
                CheckHit(drawPosition.Value);
            }

            currentTrail.transform.position = drawPosition.Value;
            lastDrawPosition = drawPosition.Value;
        }
    }

    void StartDrawing(Vector2 worldPos)
    {
        if (isDrawing) return;
        isDrawing = true;
        currentTrail = Instantiate(trailPrefab, worldPos, Quaternion.identity);
        lastDrawPosition = worldPos;
    }

    void StopDrawing()
    {
        isDrawing = false;
        currentTrail = null;
        lastDrawPosition = null;
    }

    bool IsWithinDrawZone(Vector2 worldPos)
    {
        if (allParts == null || allParts.Length == 0) return false;
        float minDist = float.MaxValue;
        foreach (var part in allParts)
        {
            if (!part.IsActivated)
            {
                float d = Vector2.Distance(worldPos, part.transform.position);
                if (d < minDist) minDist = d;
            }
        }
        if (minDist == float.MaxValue) return true; // все активированы, зона не важна
        return minDist <= maxDrawDistance;
    }

    void CheckHit(Vector2 worldPos)
    {
        if (allParts == null || allParts.Length == 0) return;

        // Активируем любую неактивированную точку в радиусе activationDistance
        RunePart closest = null;
        float closestDist = activationDistance;

        foreach (var part in allParts)
        {
            if (part.IsActivated) continue;
            float d = Vector2.Distance(worldPos, part.transform.position);
            if (d < closestDist)
            {
                closestDist = d;
                closest = part;
            }
        }

        if (closest != null)
        {
            closest.Activate();
            CheckWin();
        }
    }

    void CheckWin()
    {
        if (allParts == null || allParts.Length == 0) return;

        foreach (var part in allParts)
        {
            if (!part.IsActivated) return;
        }

        Debug.Log("Руна обведена полностью!");
        if (winPanel) winPanel.SetActive(true);
    }
}