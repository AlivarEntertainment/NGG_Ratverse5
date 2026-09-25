using TMPro;
using UnityEngine;
using System.Collections;
using System.IO;
using System;

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class PhotoSaver : MonoBehaviour
{
    [Header("Texture to save")]
    public Texture2D photoToDownload;

    [Header("UI Feedback")]
    public TextMeshProUGUI statusText;

    private bool _isSaving = false;

    public void SavePhotoToGallery()
    {
        if (_isSaving) return;
        if (photoToDownload == null)
        {
            SetStatus("No photo assigned!");
            return;
        }
        StartCoroutine(SaveRoutine());
    }

    private IEnumerator SaveRoutine()
    {
        _isSaving = true;
        SetStatus("Checking permissions...");

#if UNITY_ANDROID && !UNITY_EDITOR
        int api = GetAndroidAPI();
        if (api <= 28) // Android 9 и ниже требуют WRITE_EXTERNAL_STORAGE
        {
            if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
            {
                Permission.RequestUserPermission(Permission.ExternalStorageWrite);
                float waitTime = 0f;
                while (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite) && waitTime < 5f)
                {
                    yield return new WaitForSeconds(0.2f);
                    waitTime += 0.2f;
                }

                if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
                {
                    SetStatus("❌ Permission denied");
                    _isSaving = false;
                    yield break;
                }
            }
        }
        // Для Android 10+ разрешения на запись не нужны
#endif

        SetStatus("Converting to PNG...");
        byte[] imageData = GetPngBytes(photoToDownload);
        if (imageData == null || imageData.Length == 0)
        {
            SetStatus("Conversion failed!");
            _isSaving = false;
            yield break;
        }

        SetStatus("Saving...");
        bool success = false;

#if UNITY_ANDROID && !UNITY_EDITOR
        success = SaveAndroid(imageData);
#elif UNITY_IOS && !UNITY_EDITOR
        success = SaveiOS(imageData);
#else
        success = SaveEditor(imageData);
#endif

        SetStatus(success ? "✅ Saved to gallery!" : "❌ All methods failed!");
        _isSaving = false;
    }

    // ---------- Конвертация текстуры в PNG ----------
    private byte[] GetPngBytes(Texture2D tex)
    {
        if (tex == null)
        {
            Debug.LogError("Texture is null!");
            return null;
        }

        try
        {
            byte[] data = tex.EncodeToPNG();
            if (data != null && data.Length > 0)
                return data;
            else
                Debug.LogWarning("EncodeToPNG returned null/empty, trying fallback...");
        }
        catch (Exception e)
        {
            Debug.LogWarning("EncodeToPNG failed: " + e.Message + ", trying fallback...");
        }

        // Fallback через RenderTexture (если текстура не Read/Write)
        try
        {
            RenderTexture rt = RenderTexture.GetTemporary(
                tex.width, tex.height, 0,
                RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB
            );
            Graphics.Blit(tex, rt);

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;

            Texture2D copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            copy.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            byte[] data = copy.EncodeToPNG();
            Destroy(copy);
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError("Fallback conversion failed: " + e.Message);
            return null;
        }
    }

    // ---------- Android: вызов Java-плагина ----------
#if UNITY_ANDROID && !UNITY_EDITOR
    private bool SaveAndroid(byte[] data)
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var photoSaver = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.PhotoSaver"))
            {
                string fileName = "photo_" + DateTime.Now.Ticks + ".png";
                string folderName = "YourAppName"; // Можете изменить на своё имя папки

                return photoSaver.CallStatic<bool>("saveImageToGallery", activity, data, fileName, folderName);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Android Java plugin error: " + e.Message);
            return false;
        }
    }

    private int GetAndroidAPI()
    {
        using (var build = new AndroidJavaClass("android.os.Build$VERSION"))
            return build.GetStatic<int>("SDK_INT");
    }
#endif

    // ---------- iOS ----------
#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void _SaveImageToGallery(byte[] data, int length);

    private bool SaveiOS(byte[] data)
    {
        try
        {
            _SaveImageToGallery(data, data.Length);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("iOS error: " + e.Message);
            return false;
        }
    }
#endif

    // ---------- Редактор ----------
    private bool SaveEditor(byte[] data)
    {
        try
        {
            string path = Path.Combine(Application.dataPath, "SavedPhoto.png");
            File.WriteAllBytes(path, data);
            Debug.Log("Saved in Editor: " + path);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Editor error: " + e.Message);
            return false;
        }
    }

    private void SetStatus(string msg)
    {
        Debug.Log("[PhotoSaver] " + msg);
        if (statusText) statusText.text = msg;
    }
}