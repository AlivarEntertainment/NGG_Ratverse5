using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Runtime.InteropServices;
using TMPro;
public class FlashlightDetector : MonoBehaviour
{
    [SerializeField] private Button detectButton;
    [SerializeField] private TextMeshPro statusText;

    public GameObject[] Deleters;
    public bool isOn;
    public bool FakeBool;
    private void Start()
    {
        // 1. Инициализируем плагин при старте
        InitializePlugin();

        // 2. Настраиваем UI
       
    }

    private void InitializePlugin()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass pluginClass = new AndroidJavaClass("com.example.flashlight.FlashlightPlugin"))
            {
                AndroidJavaObject pluginInstance = pluginClass.CallStatic<AndroidJavaObject>("getInstance");
                // Передаём UnityPlayer Activity в метод init плагина
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    pluginInstance.Call("init", currentActivity);
                }
            }
            Debug.Log("Flashlight plugin initialized successfully.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to initialize flashlight plugin: {e.Message}");
        }
#endif
    }

    public void OnMouseDown()
    {
        isOn = IsFlashlightOn();
        UpdateUI(isOn);
    }

    public bool IsFlashlightOn()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return GetFlashlightStateAndroid();
#elif UNITY_IOS && !UNITY_EDITOR
        return GetFlashlightStateIOS();
#elif UNITY_EDITOR
        return FakeBool;
#else
        return false;
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private bool GetFlashlightStateAndroid()
    {
        try
        {
            using (AndroidJavaClass pluginClass = new AndroidJavaClass("com.example.flashlight.FlashlightPlugin"))
            {
                AndroidJavaObject pluginInstance = pluginClass.CallStatic<AndroidJavaObject>("getInstance");
                return pluginInstance.Call<bool>("isTorchOn");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Android flashlight check error: {e.Message}");
            return false;
        }
    }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern bool _IsTorchOn();

    private bool GetFlashlightStateIOS()
    {
        try
        {
            return _IsTorchOn();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"iOS flashlight check error: {e.Message}");
            return false;
        }
    }
#endif

    private void UpdateUI(bool isOn)
    {
        if(isOn == true)
        {   
            statusText.text = "Красота";
            for(int i =0; i<=Deleters.Length; i++)
            {
                Deleters[i].SetActive(false);
            }
            
        }
        else
        {
            statusText.text = UnityEngine.Random.Range(0, 100).ToString();
        }
    }
}