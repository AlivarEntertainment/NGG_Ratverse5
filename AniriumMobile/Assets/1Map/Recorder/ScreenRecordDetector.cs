using UnityEngine;
using UnityEngine.UI;

public class ScreenshotDetectorUI : MonoBehaviour
{
    [SerializeField] private Button checkButton;
    [SerializeField] private Text statusText;

    private void Start()
    {
        // Запускаем наблюдение при старте
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenshotDetector"))
        {
            detector.CallStatic("startObserving");
        }
#endif
        if (checkButton != null)
            checkButton.onClick.AddListener(OnCheckScreenshot);
    }

    private void OnApplicationQuit()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenshotDetector"))
        {
            detector.CallStatic("stopObserving");
        }
#endif
    }

    public void OnCheckScreenshot()
    {
        bool taken = WasScreenshotTaken();
        if (statusText != null)
        {
            statusText.text = taken ? "Скриншот сделан!" : "Скриншотов не было";
            statusText.color = taken ? Color.green : Color.white;
        }
        Debug.Log("[ScreenshotDetector] ScreenshotTaken = " + taken);
    }

    public bool WasScreenshotTaken()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenshotDetector"))
        {
            return detector.CallStatic<bool>("wasScreenshotTaken");
        }
#elif UNITY_IOS && !UNITY_EDITOR
        return _WasScreenshotTaken();
#else
        return false;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern bool _WasScreenshotTaken();
#endif
}