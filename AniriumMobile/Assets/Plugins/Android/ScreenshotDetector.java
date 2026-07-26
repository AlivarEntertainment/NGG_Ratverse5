package com.AlivarEntertainment.Ratverse; // ваш пакет

import android.content.ContentResolver;
import android.content.Context;
import android.database.ContentObserver;
import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.provider.MediaStore;
import android.util.Log;

import com.unity3d.player.UnityPlayer;

public class ScreenshotDetector {

    private static final String TAG = "ScreenshotDetector";
    private static boolean screenshotTaken = false;
    private static ContentObserver observer;

    // Вызывается один раз из Unity (например, в Start())
    public static void startObserving() {
        Context ctx = UnityPlayer.currentActivity.getApplicationContext();
        ContentResolver resolver = ctx.getContentResolver();

        // Удаляем предыдущего наблюдателя, если был
        if (observer != null) {
            resolver.unregisterContentObserver(observer);
        }

        observer = new ContentObserver(new Handler(Looper.getMainLooper())) {
            @Override
            public void onChange(boolean selfChange, Uri uri) {
                super.onChange(selfChange, uri);
                // Проверяем, что изменение касается изображений
                if (uri != null && uri.toString().contains("images")) {
                    Log.d(TAG, "New image detected via ContentObserver: " + uri);
                    screenshotTaken = true;
                }
            }
        };

        // Наблюдаем за внешним хранилищем изображений
        resolver.registerContentObserver(
            MediaStore.Images.Media.EXTERNAL_CONTENT_URI,
            true,  // уведомлять об изменениях в подпапках
            observer
        );
        Log.d(TAG, "ContentObserver registered");
    }

    // Вызывается при нажатии кнопки – возвращает true и сбрасывает флаг
    public static boolean wasScreenshotTaken() {
        boolean result = screenshotTaken;
        Log.d(TAG, "wasScreenshotTaken = " + result);
        if (result) {
            screenshotTaken = false; // сброс после проверки
        }
        return result;
    }

    // Остановка наблюдателя при выходе (можно вызвать из OnApplicationQuit)
    public static void stopObserving() {
        if (observer != null) {
            Context ctx = UnityPlayer.currentActivity.getApplicationContext();
            ctx.getContentResolver().unregisterContentObserver(observer);
            observer = null;
            Log.d(TAG, "ContentObserver unregistered");
        }
    }
}