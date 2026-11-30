using UnityEngine;
using UnityEngine.Android;
using Unity.Notifications.Android;
using System;
using System.Collections;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    private const string CHANNEL_ID = "password_channel_v2";

    private bool initialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

#if UNITY_ANDROID && !UNITY_EDITOR
        InitializeNotifications();
#endif
    }

    private void InitializeNotifications()
    {
        Debug.Log("[NOTIFICATION] Инициализация...");

        AndroidNotificationCenter.Initialize();

        AndroidNotificationChannel channel = new AndroidNotificationChannel()
        {
            Id = CHANNEL_ID,
            Name = "Игровые пароли",
            Description = "Уведомления с паролями",
            Importance = Importance.High,
            EnableVibration = true,
            EnableLights = true,
            CanShowBadge = true
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        initialized = true;

        Debug.Log("[NOTIFICATION] Канал создан!");

        StartCoroutine(RequestPermission());
    }

    private IEnumerator RequestPermission()
    {
        // Android 13+
        var request = new PermissionRequest();

        while (request.Status == PermissionStatus.RequestPending)
        {
            yield return null;
        }

        Debug.Log("[NOTIFICATION] Permission: " + request.Status);
        Debug.Log("[NOTIFICATION] OS Permission: " +
                  AndroidNotificationCenter.UserPermissionToPost);
    }

    public void SendPasswordNotification(string password)
    {
#if UNITY_EDITOR
        Debug.Log("[TEST] Пароль: " + password);
        return;
#endif

#if UNITY_ANDROID
        if (!initialized)
        {
            Debug.LogError("[NOTIFICATION] Manager не инициализирован!");
            return;
        }

        var permission = AndroidNotificationCenter.UserPermissionToPost;

        Debug.Log("[NOTIFICATION] Текущее разрешение: " + permission);

        if (permission != PermissionStatus.Allowed)
        {
            Debug.LogError("[NOTIFICATION] Нет разрешения на уведомления!");
            return;
        }

        AndroidNotification notification = new AndroidNotification()
        {
            Title = "Ваш пароль доступа",
            Text = "Новый пароль: " + password,
            FireTime = DateTime.Now.AddSeconds(5),
            ShowInForeground = true,
            ShouldAutoCancel = true
        };

        int notificationId = AndroidNotificationCenter.SendNotification(
            notification,
            CHANNEL_ID
        );

        Debug.LogError(
            "[NOTIFICATION] Отправлено. ID: " + notificationId
        );
#endif
    }
}