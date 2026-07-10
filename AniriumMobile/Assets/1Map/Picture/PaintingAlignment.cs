using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintingAlignment : MonoBehaviour
{
    [Header("Настройки инерции")]
    public float rotationSpeed = 50f;   // сила одного «толчка»
    public float damping = 0.95f;       // затухание (0.9–0.99)

    [Header("Допуск идеального положения")]
    public float perfectAngleThreshold = 0.5f;  // градусы

    [Header("UI обратная связь")]
    //public Text statusText;             // перетащите текст с Canvas

    private float angularVelocity = 0f; // текущая угловая скорость
    private bool isPerfect = false;

    void FixedUpdate()
    {
        //if (isPerfect) return; // больше не двигаем

        // 1. Обработка ввода
        HandleInput();

        // 2. Применение скорости и затухания
        transform.Rotate(0, 0, angularVelocity * Time.deltaTime);
        angularVelocity *= damping;

        // 3. Проверка идеального положения
        CheckPerfectAlignment();
    }
    void HandleInput()
    {
        // Для мыши / тача
        if (Input.GetMouseButton(0)) // или Input.touchCount > 0
        {
            Vector2 inputPos = Input.mousePosition;
            float halfScreen = Screen.width / 2f;

            if (inputPos.x < halfScreen)
            {
                // Левая половина – вращаем против часовой (положительный угол Z)
                angularVelocity -= rotationSpeed * Time.deltaTime;
            }
            else
            {
                // Правая половина – вращаем по часовой (отрицательный угол Z)
                angularVelocity += rotationSpeed * Time.deltaTime;
            }
        }
        // Примечание: в реальном мобильном проекте используйте Touch, код аналогичен.
    }
    void CheckPerfectAlignment()
    {
        // Приводим угол к диапазону (-180, 180)
        float angle = transform.eulerAngles.z;
        if (angle > 180f) angle -= 360f;

        if (Mathf.Abs(angle) < perfectAngleThreshold && Mathf.Abs(angularVelocity) < 1f)
        {   
            StartCoroutine(StartCountDown());
        }
        else
        {   
            Debug.Log("Угол: " + angle + "°");
            /*if (statusText != null)
                statusText.text = $"Угол: {angle:F1}°";*/
        }
    }
    IEnumerator StartCountDown()
    {
        yield return new WaitForSeconds(2f);
        float angle = transform.eulerAngles.z;
        if (angle > 180f) angle -= 360f;

        if (Mathf.Abs(angle) < perfectAngleThreshold && Mathf.Abs(angularVelocity) < 1f)
        {
            // Считаем, что картина идеально ровная
            isPerfect = true;
            angularVelocity = 0f;
            transform.rotation = Quaternion.identity; // точно 0 градусов
            Debug.Log("Идеально°");
            /*if (statusText != null)
                statusText.text = "Идеально!";*/
        }
    }
}
