using UnityEngine;
using UnityEngine.UI;

public class VideoDetector : MonoBehaviour
{
    [SerializeField] private Button checkButton;
    [SerializeField] private Text statusText;

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        // Запускаем наблюдатель за видеофайлами
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenRecordingDetector"))
        {
            detector.CallStatic("startObserving");
        }
#endif

        if (checkButton != null)
            checkButton.onClick.AddListener(OnCheckRecording);
    }

    private void OnApplicationQuit()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenRecordingDetector"))
        {
            detector.CallStatic("stopObserving");
        }
#endif
    }

    public void OnCheckRecording()
    {
        bool isRecording = IsScreenRecording();
        if (statusText != null)
        {
            statusText.text = isRecording ? "Идёт запись экрана!" : "Запись экрана не активна";
            statusText.color = isRecording ? Color.red : Color.green;
        }
        Debug.Log("[ScreenRecording] IsRecording = " + isRecording);
    }

    public bool IsScreenRecording()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass detector = new AndroidJavaClass("com.AlivarEntertainment.Ratverse.ScreenRecordingDetector"))
        {
            return detector.CallStatic<bool>("isRecording");
        }
#else
        return false;
#endif
    }
}