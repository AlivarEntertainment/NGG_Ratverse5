using UnityEngine;
using System.Collections;

/// <summary>
/// Скрипт хаотичного движения овцы в локальных координатах (относительно родителя).
/// </summary>
public class SheepRandomMovement : MonoBehaviour
{
    [Header("Параметры движения")]
    [Tooltip("Минимальная скорость движения (в локальных единицах/сек)")]
    public float minSpeed = 0.5f;
    [Tooltip("Максимальная скорость движения")]
    public float maxSpeed = 2.0f;

    [Tooltip("Минимальное время движения (сек)")]
    public float minMoveTime = 1.0f;
    [Tooltip("Максимальное время движения (сек)")]
    public float maxMoveTime = 4.0f;

    [Tooltip("Минимальное время остановки (сек)")]
    public float minStopTime = 0.5f;
    [Tooltip("Максимальное время остановки (сек)")]
    public float maxStopTime = 2.0f;

    [Header("Границы зоны (локальные координаты)")]
    [Tooltip("Левая нижняя граница (X, Y) в локальном пространстве родителя")]
    public Vector2 zoneMinLocal;
    [Tooltip("Правая верхняя граница (X, Y) в локальном пространстве родителя")]
    public Vector2 zoneMaxLocal;

    [Header("Поворот спрайта")]
    [Tooltip("Поворачивать ли спрайт в сторону движения (локально)")]
    public bool rotateSprite = true;

    private Vector2 localDirection;    // текущее направление в локальном пространстве (нормализованное)
    private float speed;              // текущая скорость
    private bool isMoving = false;    // флаг движения

    private void Start()
    {
        // Запускаем бесконечный цикл
        StartCoroutine(MovementRoutine());
    }

    private IEnumerator MovementRoutine()
    {
        while (true)
        {
            // ---- Фаза движения ----
            speed = Random.Range(minSpeed, maxSpeed);
            float moveDuration = Random.Range(minMoveTime, maxMoveTime);

            // Случайное направление в локальном пространстве (угол от 0 до 360°)
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            localDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;

            isMoving = true;
            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                // Вычисляем новую локальную позицию
                Vector2 newLocalPos = (Vector2)transform.localPosition + localDirection * speed * Time.deltaTime;

                // Ограничиваем локальными границами
                newLocalPos.x = Mathf.Clamp(newLocalPos.x, zoneMinLocal.x, zoneMaxLocal.x);
                newLocalPos.y = Mathf.Clamp(newLocalPos.y, zoneMinLocal.y, zoneMaxLocal.y);
                transform.localPosition = newLocalPos;

                // Если упёрлись в локальную границу — отражаем направление
                if (transform.localPosition.x <= zoneMinLocal.x || transform.localPosition.x >= zoneMaxLocal.x)
                    localDirection.x = -localDirection.x;
                if (transform.localPosition.y <= zoneMinLocal.y || transform.localPosition.y >= zoneMaxLocal.y)
                    localDirection.y = -localDirection.y;

                // Поворот спрайта (локальный поворот)
                if (rotateSprite && localDirection != Vector2.zero)
                {
                    float targetAngle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg;
                    // Применяем локальное вращение (относительно родителя)
                    transform.localRotation = Quaternion.Euler(0, 0, targetAngle);
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            // ---- Фаза остановки ----
            isMoving = false;
            float stopDuration = Random.Range(minStopTime, maxStopTime);
            yield return new WaitForSeconds(stopDuration);
        }
    }

    /// <summary>
    /// Возвращает, движется ли овца в данный момент.
    /// </summary>
    public bool IsMoving() => isMoving;
}