// Файл: FlashlightPlugin.java (положить в папку Assets/Plugins/Android/com/example/flashlight/)
package com.example.flashlight;

import android.content.Context;
import android.hardware.camera2.CameraManager;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;

public class FlashlightPlugin {
    private static final String TAG = "FlashlightPlugin";
    private static FlashlightPlugin instance = null;
    private CameraManager cameraManager;
    private String cameraId;
    private volatile boolean isTorchOn = false;
    private CameraManager.TorchCallback torchCallback;

    // Получение синглтона
    public static FlashlightPlugin getInstance() {
        if (instance == null) {
            instance = new FlashlightPlugin();
        }
        return instance;
    }

    // Инициализация: получаем ID камеры и регистрируем слушатель
    public void init(Context context) {
        if (cameraManager != null) {
            return;
        }

        cameraManager = (CameraManager) context.getSystemService(Context.CAMERA_SERVICE);

        try {
            // Получаем ID первой (обычно задней) камеры
            if (cameraManager != null && cameraManager.getCameraIdList().length > 0) {
                cameraId = cameraManager.getCameraIdList()[0];
            } else {
                Log.e(TAG, "No camera found!");
                return;
            }

            // Регистрируем слушатель событий фонарика (доступен с Android 6.0)
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
                torchCallback = new CameraManager.TorchCallback() {
                    @Override
                    public void onTorchModeChanged(String cameraId, boolean enabled) {
                        super.onTorchModeChanged(cameraId, enabled);
                        // Важно: этот метод вызывается в системном потоке, обновляем нашу переменную
                        Log.d(TAG, "Torch state changed via callback: " + enabled);
                        isTorchOn = enabled;
                    }

                    @Override
                    public void onTorchModeUnavailable(String cameraId) {
                        super.onTorchModeUnavailable(cameraId);
                        Log.d(TAG, "Torch mode unavailable for camera: " + cameraId);
                        isTorchOn = false;
                    }
                };
                // Используем Main Looper, чтобы избежать проблем с потоками
                cameraManager.registerTorchCallback(torchCallback, new Handler(Looper.getMainLooper()));
            }
        } catch (Exception e) {
            Log.e(TAG, "Error during initialization: ", e);
        }
    }

    // Включение/выключение фонарика
    public void setTorchMode(boolean enabled) {
        if (cameraManager != null && cameraId != null) {
            try {
                cameraManager.setTorchMode(cameraId, enabled);
                // isTorchOn будет обновлено автоматически вызовом onTorchModeChanged
            } catch (Exception e) {
                Log.e(TAG, "Error setting torch mode: ", e);
            }
        }
    }

    // Метод для получения статуса: ВКЛЮЧЁН ли фонарик сейчас
    public boolean isTorchOn() {
        return isTorchOn;
    }
}