// Файл: FlashlightPlugin.java (положить в папку Assets/Plugins/Android/com/example/flashlight/)
package com.example.flashlight;

import android.content.Context;
import android.content.pm.PackageManager;
import android.hardware.Camera;
import android.hardware.camera2.CameraManager;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;

public class FlashlightPlugin {
    private static final String TAG = "FlashlightPlugin";
    private static FlashlightPlugin instance = null;
    
    // Основные компоненты для Camera2
    private CameraManager cameraManager;
    private String cameraId;
    private volatile boolean isTorchOn = false;
    private CameraManager.TorchCallback torchCallback;
    
    // Резервный компонент для старого Camera API
    private Camera oldCamera = null;
    private int oldCameraId = 0;          // обычно 0 – задняя камера
    private boolean usingCamera2 = true;  // флаг, какой метод используется
    
    // Получение синглтона
    public static FlashlightPlugin getInstance() {
        if (instance == null) {
            instance = new FlashlightPlugin();
        }
        return instance;
    }
    
    // Инициализация: пробуем Camera2, если не выходит – переключаемся на старый API
    public void init(Context context) {
        // Если уже инициализированы, выходим
        if (cameraManager != null || oldCamera != null) {
            return;
        }
        
        // Проверяем наличие вспышки на устройстве (опционально)
        if (!context.getPackageManager().hasSystemFeature(PackageManager.FEATURE_CAMERA_FLASH)) {
            Log.e(TAG, "Device does not have flash!");
            return;
        }
        
        // Пытаемся инициализировать Camera2
        try {
            cameraManager = (CameraManager) context.getSystemService(Context.CAMERA_SERVICE);
            if (cameraManager != null && cameraManager.getCameraIdList().length > 0) {
                cameraId = cameraManager.getCameraIdList()[0];
                // Регистрируем слушатель (доступно с Android 6.0)
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
                    torchCallback = new CameraManager.TorchCallback() {
                        @Override
                        public void onTorchModeChanged(String cameraId, boolean enabled) {
                            super.onTorchModeChanged(cameraId, enabled);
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
                    cameraManager.registerTorchCallback(torchCallback, new Handler(Looper.getMainLooper()));
                    usingCamera2 = true;
                    Log.d(TAG, "Camera2 initialized successfully.");
                } else {
                    // На Android < 6.0 Camera2 не поддерживается, сразу переключаемся
                    switchToOldCamera();
                }
            } else {
                // Не удалось получить список камер — переключаемся
                switchToOldCamera();
            }
        } catch (Exception e) {
            Log.e(TAG, "Camera2 init failed, falling back to old Camera API: ", e);
            switchToOldCamera();
        }
    }
    
    // Переключение на использование старого Camera API
    private void switchToOldCamera() {
        usingCamera2 = false;
        // Освобождаем ресурсы Camera2, если были
        if (cameraManager != null && torchCallback != null && Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
            try {
                cameraManager.unregisterTorchCallback(torchCallback);
            } catch (Exception ignored) {}
        }
        cameraManager = null;
        cameraId = null;
        
        // Пробуем открыть старую камеру (пока только при первом включении)
        try {
            oldCamera = Camera.open(oldCameraId);
            if (oldCamera == null) {
                // Если не открылась, попробуем другую (например, 1)
                oldCameraId = 1;
                oldCamera = Camera.open(oldCameraId);
            }
            if (oldCamera != null) {
                Log.d(TAG, "Old Camera API initialized, camera opened.");
                // Камера открыта, но пока не используется (параметры установим при setTorchMode)
                // Можно сразу освободить, но мы оставим открытой для быстрой работы.
            } else {
                Log.e(TAG, "Failed to open any camera for old API.");
            }
        } catch (Exception e) {
            Log.e(TAG, "Failed to open old camera: ", e);
        }
    }
    
    // Включение/выключение фонарика с автоматическим fallback
    public void setTorchMode(boolean enabled) {
        if (usingCamera2) {
            try {
                if (cameraManager != null && cameraId != null) {
                    cameraManager.setTorchMode(cameraId, enabled);
                    // isTorchOn обновится через callback, но если callback не приходит, установим вручную
                    // (на случай, если устройство не генерирует callback)
                    isTorchOn = enabled;
                    return;
                } else {
                    // Если cameraManager или cameraId null, переключаемся на старый API
                    switchToOldCamera();
                }
            } catch (Exception e) {
                Log.e(TAG, "Camera2 setTorchMode failed, switching to old API: ", e);
                // Переключаемся и повторяем попытку
                switchToOldCamera();
                // После переключения повторяем вызов (рекурсивно, но только один раз)
                setTorchModeOld(enabled);
                return;
            }
        }
        // Если используем старый API или произошло переключение
        setTorchModeOld(enabled);
    }
    
    // Резервный метод через старый Camera API
    private void setTorchModeOld(boolean enabled) {
        if (oldCamera == null) {
            // Пытаемся открыть камеру, если ещё не открыта
            try {
                oldCamera = Camera.open(oldCameraId);
                if (oldCamera == null) {
                    Log.e(TAG, "Old camera is null, cannot set torch.");
                    return;
                }
            } catch (Exception e) {
                Log.e(TAG, "Failed to open old camera for torch: ", e);
                return;
            }
        }
        
        try {
            Camera.Parameters params = oldCamera.getParameters();
            if (enabled) {
                params.setFlashMode(Camera.Parameters.FLASH_MODE_TORCH);
            } else {
                params.setFlashMode(Camera.Parameters.FLASH_MODE_OFF);
            }
            oldCamera.setParameters(params);
            isTorchOn = enabled;
            Log.d(TAG, "Old API: torch set to " + enabled);
        } catch (Exception e) {
            Log.e(TAG, "Failed to set torch mode via old API: ", e);
            // Если не сработало, пробуем переоткрыть камеру и повторить
            try {
                oldCamera.release();
                oldCamera = null;
                oldCamera = Camera.open(oldCameraId);
                if (oldCamera != null) {
                    Camera.Parameters params = oldCamera.getParameters();
                    if (enabled) params.setFlashMode(Camera.Parameters.FLASH_MODE_TORCH);
                    else params.setFlashMode(Camera.Parameters.FLASH_MODE_OFF);
                    oldCamera.setParameters(params);
                    isTorchOn = enabled;
                    Log.d(TAG, "Old API retry succeeded.");
                }
            } catch (Exception ex) {
                Log.e(TAG, "Old API retry also failed: ", ex);
            }
        }
    }
    
    // Метод для получения статуса (синхронизировано)
    public boolean isTorchOn() {
        return isTorchOn;
    }
    
    // Освобождение ресурсов (вызывать при завершении работы приложения)
    public void release() {
        if (oldCamera != null) {
            try {
                // Перед освобождением выключаем фонарик
                Camera.Parameters params = oldCamera.getParameters();
                params.setFlashMode(Camera.Parameters.FLASH_MODE_OFF);
                oldCamera.setParameters(params);
                oldCamera.release();
                oldCamera = null;
                Log.d(TAG, "Old camera released.");
            } catch (Exception e) {
                Log.e(TAG, "Error releasing old camera: ", e);
            }
        }
        if (cameraManager != null && torchCallback != null && Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
            try {
                cameraManager.unregisterTorchCallback(torchCallback);
            } catch (Exception ignored) {}
        }
        cameraManager = null;
        cameraId = null;
        usingCamera2 = true; // сброс для следующей инициализации
        isTorchOn = false;
    }
}