using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class PasswordTrigger2D : MonoBehaviour
{
    [Header("Настройки")]
    public float notificationDelay = 0.5f;

    private bool hasTriggered = false;

    private void Start()
    {
        Collider2D col = GetComponent<Collider2D>();

        if (!col.isTrigger)
        {
            Debug.LogError("[PasswordTrigger2D] Включи Is Trigger!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[PasswordTrigger2D] Обнаружен объект: " + other.name);

        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            Debug.Log("[PasswordTrigger2D] Игрок вошёл в триггер!");

            string password = GeneratePassword(4);

            Debug.Log("[PasswordTrigger2D] Пароль: " + password);

            StartCoroutine(SendNotificationDelayed(password));
        }
    }

    private IEnumerator SendNotificationDelayed(string password)
    {
        yield return new WaitForSeconds(notificationDelay);

        SendNotificationWithPassword(password);
    }

    private string GeneratePassword(int length)
    {
        const string chars = "0123456789";

        char[] password = new char[length];

        for (int i = 0; i < length; i++)
        {
            password[i] = chars[Random.Range(0, chars.Length)];
        }

        return new string(password);
    }

    private void SendNotificationWithPassword(string password)
    {
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.SendPasswordNotification(password);
        }
        else
        {
            Debug.LogError(
                "[PasswordTrigger2D] NotificationManager не найден!"
            );
        }
    }
}