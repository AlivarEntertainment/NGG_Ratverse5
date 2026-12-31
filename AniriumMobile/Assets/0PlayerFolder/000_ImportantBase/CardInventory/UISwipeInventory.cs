using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class UISwipeInventory : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Swipe Settings")]
    [Tooltip("Минимальная длина свайпа в пикселях (зависит от разрешения)")]
    [SerializeField] private float minSwipeDistance = 120f;

    [Tooltip("Максимальное отклонение по вертикали (пиксели)")]
    [SerializeField] private float maxVerticalDeviation = 150f;

    [Tooltip("Минимальная скорость свайпа (пикс/сек). 0 — не проверять")]
    [SerializeField] private float minSwipeSpeed = 0f;

    [Header("State")]
    [SerializeField] private bool isClosed = false;
    public bool IsClosed
    {
        get => isClosed;
        private set => isClosed = value;
    }

    [Header("Events")]
    [Tooltip("Свайп влево — инвентарь закрывается (IsClosed = true)")]
    public UnityEvent onSwipeLeft;

    [Tooltip("Свайп вправо при IsClosed == true — инвентарь открывается (IsClosed = false)")]
    public UnityEvent onSwipeRight;

    private Vector2 startPosition;
    private float startTime;

    // ============ Drag callbacks ============

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = eventData.position;
        startTime = Time.unscaledTime;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Обязателен, иначе Unity не выставит pointerDrag
        // и IBeginDragHandler/IEndDragHandler не сработают.
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 endPosition = eventData.position;
        Vector2 delta = endPosition - startPosition;

        // 1) Слишком короткий свайп
        if (delta.magnitude < minSwipeDistance) return;

        // 2) Слишком сильное вертикальное отклонение
        if (Mathf.Abs(delta.y) > maxVerticalDeviation) return;

        // 3) Проверка скорости (опционально)
        if (minSwipeSpeed > 0f)
        {
            float time = Mathf.Max(Time.unscaledTime - startTime, 0.0001f);
            if (delta.magnitude / time < minSwipeSpeed) return;
        }

        // Свайп влево
        if (delta.x < 0f)
        {
            if (!isClosed)
            {
                isClosed = true;
                onSwipeLeft?.Invoke();
            }
        }
        // Свайп вправо (только если уже закрыт)
        else if (delta.x > 0f)
        {
            if (isClosed)
            {
                isClosed = false;
                onSwipeRight?.Invoke();
            }
        }
    }
}