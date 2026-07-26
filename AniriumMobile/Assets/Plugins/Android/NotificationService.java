package com.AlivarEntertainment.Ratverse; // ваш пакет

import android.service.notification.NotificationListenerService;
import android.service.notification.StatusBarNotification;
import android.util.Log;

public class NotificationService extends NotificationListenerService {

    private static final String TAG = "ScreenRecordNotif";
    private static final String SCREEN_RECORDER_PACKAGE = "com.miui.screenrecorder";
    private static boolean isScreenRecording = false;

    @Override
    public void onNotificationPosted(StatusBarNotification sbn) {
        if (SCREEN_RECORDER_PACKAGE.equals(sbn.getPackageName())) {
            Log.d(TAG, "Screen recorder notification POSTED");
            isScreenRecording = true;
        }
    }

    @Override
    public void onNotificationRemoved(StatusBarNotification sbn) {
        if (SCREEN_RECORDER_PACKAGE.equals(sbn.getPackageName())) {
            Log.d(TAG, "Screen recorder notification REMOVED");
            isScreenRecording = false;
        }
    }

    // Метод для вызова из Unity
    public static boolean isRecording() {
        Log.d(TAG, "isRecording = " + isScreenRecording);
        return isScreenRecording;
    }
}