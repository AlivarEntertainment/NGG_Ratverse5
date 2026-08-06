using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Перемещает объект по локальной оси X в соответствии со значением Scrollbar.
/// </summary>
public class MoveObjectWithScrollbar : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Скролбар, значение которого управляет положением")]
    //public GameObject ScrollActivator;
    public GameObject ScrollObject;
    public Scrollbar scrollbar;

    [Tooltip("Объект, который будет перемещаться (если не указан, используется текущий)")]
    public Transform objectToMove;

    [Header("Диапазон перемещения (локальные координаты)")]
    [Tooltip("Минимальная локальная координата X")]
    public float minX = -10f;

    [Tooltip("Максимальная локальная координата X")]
    public float maxX = 10f;

    private void Start()
    {   
        ScrollObject.SetActive(true);
        if (objectToMove == null)
            objectToMove = transform;

        if (scrollbar != null)
        {
            scrollbar.onValueChanged.AddListener(OnScrollbarValueChanged);
            OnScrollbarValueChanged(scrollbar.value);
        }
        else
        {
            Debug.LogError("Scrollbar не назначен в инспекторе!", this);
        }
    }

    private void OnScrollbarValueChanged(float value)
    {
        float targetX = Mathf.Lerp(minX, maxX, value);
        Vector3 localPos = objectToMove.localPosition;
        localPos.x = targetX;
        objectToMove.localPosition = localPos;   // ← теперь локальные координаты
    }

    private void OnDestroy()
    {
        if (scrollbar != null)
            scrollbar.onValueChanged.RemoveListener(OnScrollbarValueChanged);
    }
}