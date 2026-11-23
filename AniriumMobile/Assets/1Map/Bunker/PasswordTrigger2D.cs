using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PasswordTrigger2D : MonoBehaviour
{
    [Tooltip("Задержка перед отправкой уведомления после входа в триггер (в секундах)")]
    public float notificationDelay = 0.5f;

    private bool hasTriggered = false; // Чтобы уведомление не спамилось

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            
            string password = GeneratePassword(4);
            
            // Запускаем корутину, которая может принимать параметры
            StartCoroutine(SendNotificationDelayed(password));
        }
    }

    // Убедитесь, что метод SendNotificationDelayed у вас есть (он был в исходном коде)
    System.Collections.IEnumerator SendNotificationDelayed(string password)
    {
        yield return new WaitForSeconds(notificationDelay);
        SendNotificationWithPassword(password);
    }

    // Простой генератор пароля
    string GeneratePassword(int length)
    {
        const string chars = "0123456789";
        char[] password = new char[length];
        for (int i = 0; i < length; i++)
        {
            password[i] = chars[Random.Range(0, chars.Length)];
        }
        return new string(password);
    }

    // Вспомогательный метод для отправки
    void SendNotificationWithPassword(string password)
    {
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.SendPasswordNotification(password);
        }
        else
        {
            Debug.LogError("[PasswordTrigger2D] NotificationManager не найден на сцене!");
        }
    }
}