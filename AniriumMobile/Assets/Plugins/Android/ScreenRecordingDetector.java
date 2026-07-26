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

import java.io.File;

public class ScreenRecordingDetector {

    private static final String TAG = "ScreenRecDetector";
    private static boolean screenRecording = false;
    private static long lastVideoAddedTime = 0;
    private static ContentObserver videoObserver;

    /**
     * Вызвать один раз при старте приложения (Start).
     */
    public static void startObserving() {
        try {
            Context ctx = UnityPlayer.currentActivity.getApplicationContext();
            ContentResolver resolver = ctx.getContentResolver();

            // Наблюдатель за видео-файлами
            videoObserver = new ContentObserver(new Handler(Looper.getMainLooper())) {
                @Override
                public void onChange(boolean selfChange, Uri uri) {
                    if (uri != null && uri.toString().contains("video")) {
                        Log.d(TAG, "Video content changed: " + uri);
                        lastVideoAddedTime = System.currentTimeMillis();
                        screenRecording = true;
                    }
                }
            };
            resolver.registerContentObserver(
                MediaStore.Video.Media.EXTERNAL_CONTENT_URI,
                true,
                videoObserver
            );

            // Проверим временные файлы в папке ScreenRecorder (если есть)
            checkTemporaryRecordFiles(ctx);

            Log.d(TAG, "Screen recording observer ready. Status: " + screenRecording);
        } catch (Exception e) {
            Log.e(TAG, "Error starting observer: " + e.getMessage());
        }
    }

    /**
     * Возвращает true, если есть признаки активной записи экрана.
     */
    public static boolean isRecording() {
        // Сброс флага, если долго не было новых видео (2 минуты)
        if (screenRecording && System.currentTimeMillis() - lastVideoAddedTime > 3_000) {
            screenRecording = false;
            Log.d(TAG, "Recording flag reset due to timeout");
        }
        Log.d(TAG, "isRecording = " + screenRecording + " (last video: " + lastVideoAddedTime + ")");
        return screenRecording;
    }

    /**
     * Остановка наблюдателя (вызывать при выходе).
     */
    public static void stopObserving() {
        try {
            Context ctx = UnityPlayer.currentActivity.getApplicationContext();
            if (videoObserver != null) {
                ctx.getContentResolver().unregisterContentObserver(videoObserver);
                videoObserver = null;
            }
            Log.d(TAG, "Observer stopped");
        } catch (Exception e) {
            Log.e(TAG, "Error stopping observer: " + e.getMessage());
        }
    }

    // Проверка папки DCIM/ScreenRecorder на наличие свежих файлов
    private static void checkTemporaryRecordFiles(Context ctx) {
        try {
            File screenRecDir = new File("/sdcard/DCIM/ScreenRecorder");
            if (screenRecDir.exists() && screenRecDir.isDirectory()) {
                File[] files = screenRecDir.listFiles();
                if (files != null) {
                    for (File f : files) {
                        if (f.getName().endsWith(".mp4.tmp") || f.getName().endsWith(".mp4")) {
                            long modified = f.lastModified();
                            if (System.currentTimeMillis() - modified < 60_000) {
                                screenRecording = true;
                                lastVideoAddedTime = modified;
                                Log.d(TAG, "Active recording file found: " + f.getName());
                                break;
                            }
                        }
                    }
                }
            }
        } catch (Exception e) {
            Log.w(TAG, "Cannot check ScreenRecorder folder: " + e.getMessage());
        }
    }
}