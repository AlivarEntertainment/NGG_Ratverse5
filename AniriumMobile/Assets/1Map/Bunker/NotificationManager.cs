using System.Collections;
using UnityEngine;
using Unity.Notifications; // Единый API
using Unity.Notifications.Android; // Для Android-специфичных настроек
using System;
public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    // ID канала для Android (должен быть уникальным)
    private const string ANDROID_CHANNEL_ID = "password_channel_01";

    void Awake()
    {
        // Синглтон для удобного доступа
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Инициализация при старте
        InitializeNotifications();
    }

    void InitializeNotifications()
    {
        // Проверяем, запущено ли приложение в редакторе
        if (Application.isEditor)
        {
            Debug.Log("[NotificationManager] Работа в редакторе. Реальные уведомления отправляться не будут.");
            return;
        }

        // Инициализация для мобильных платформ
        // Настройка аргументов для Android (создание канала)
        var args = NotificationCenterArgs.Default;
        args.AndroidChannelId = ANDROID_CHANNEL_ID;
        args.AndroidChannelName = "Игровые пароли"; // Имя, видимое пользователю
        args.AndroidChannelDescription = "Уведомления с паролями от игры";
        
        NotificationCenter.Initialize(args);
        Debug.Log("[NotificationManager] Система уведомлений инициализирована.");

        // Запрашиваем разрешение (необходимо для Android 13+ и iOS)
        StartCoroutine(RequestPermissionCoroutine());
    }

    IEnumerator RequestPermissionCoroutine()
    {
        var request = NotificationCenter.RequestPermission();
        // Ждем, пока пользователь не ответит на запрос
        if (request.Status == NotificationsPermissionStatus.RequestPending)
        {
            yield return request;
        }
        Debug.Log($"[NotificationManager] Статус разрешения: {request.Status}");
    }

    /// <summary>
    /// Отправляет локальное уведомление с паролем.
    /// </summary>
    /// <param name="password">Сгенерированный пароль</param>
    public void SendPasswordNotification(string password)
    {
        string title = "🔐 Ваш пароль доступа";
        string body = $"Сгенерирован новый пароль: {password}. Никому его не сообщайте.";

        // В редакторе просто выводим в консоль для симуляции
        if (Application.isEditor)
        {
            Debug.Log($"[СИМУЛЯЦИЯ УВЕДОМЛЕНИЯ] {title}\n{body}");
            // Здесь при желании можно добавить вывод в UI (например, через OnGUI)
            return;
        }

        // Создаем объект уведомления (общий для обеих платформ)
        var notification = new Notification()
        {
            Title = title,
            Text = body
        };

        // Отправляем уведомление немедленно
        // (В реальном приложении можно использовать ScheduleNotification для отложенной отправки)
        NotificationCenter.ScheduleNotification(notification, new NotificationIntervalSchedule(TimeSpan.Zero));
        Debug.Log($"[NotificationManager] Уведомление отправлено с паролем: {password}");
    }
    
    // Опционально: обработка клика по уведомлению
    // (Требует дополнительной настройки для каждой платформы)
    // void OnApplicationFocus(bool hasFocus) { ... }
}