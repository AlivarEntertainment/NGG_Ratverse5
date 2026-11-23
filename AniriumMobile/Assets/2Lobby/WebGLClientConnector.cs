// WebGLClientConnector.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WebGLClientConnector : MonoBehaviour
{
    [Header("Поля")]
    public TMP_InputField IpText;
    public TMP_InputField playerName;

    public static bool AutoDiscoveryMode = false;

    private const string TAG = "[Menu]";

    [Header("Сцены")]
    [SerializeField] private int connectionSceneIndex = 1;

    private void Start()
    {
        if (ConnectionData.Instance != null)
        {
            if (playerName != null)
                playerName.text = ConnectionData.Instance.PlayerName;

            if (!string.IsNullOrEmpty(ConnectionData.Instance.ServerAddress)
                && IpText != null)
            {
                IpText.text = ConnectionData.Instance.ServerAddress;
            }
        }

        if (IpText == null)
            Debug.LogWarning($"{TAG} IpText не назначен!");

        if (playerName == null)
            Debug.LogWarning($"{TAG} PlayerName не назначен!");
    }

    private void SavePlayerName()
    {
        if (ConnectionData.Instance == null)
            return;

        string name = playerName != null
            ? playerName.text.Trim()
            : "Player";

        ConnectionData.Instance.PlayerName =
            string.IsNullOrEmpty(name) ? "Player" : name;
    }

    // АВТОМАТИЧЕСКИЙ ПОИСК
    public void OnAutoFindClick()
    {
        SavePlayerName();

        AutoDiscoveryMode = true;

        if (ConnectionData.Instance != null)
            ConnectionData.Instance.ServerAddress = "";

        Debug.Log($"{TAG} Запуск автоматического поиска");

        SceneManager.LoadScene(connectionSceneIndex);
    }

    // РУЧНОЕ ПОДКЛЮЧЕНИЕ
    public void OnStartButton()
    {
        if (IpText == null)
            return;

        string address = IpText.text.Trim();

        if (string.IsNullOrEmpty(address))
        {
            Debug.LogWarning($"{TAG} IP не введён");
            return;
        }

        if (address == "127.0.0.1")
        {
            Debug.LogWarning($"{TAG} Нельзя использовать localhost");
            return;
        }

        SavePlayerName();

        if (ConnectionData.Instance != null)
            ConnectionData.Instance.ServerAddress = address;

        AutoDiscoveryMode = false;

        Debug.Log($"{TAG} Ручное подключение: {address}");

        SceneManager.LoadScene(connectionSceneIndex);
    }

    public void OnSkinButtonClick(int id)
    {
        if (ConnectionData.Instance != null)
            ConnectionData.Instance.Color = id;
    }

    public void OnEnterIpClick(string value)
    {
        if (IpText != null)
            IpText.text += value;
    }

    public void OnClearIpClick()
    {
        if (IpText != null)
            IpText.text = "";
    }

    public void OnConnectionError()
    {
        Debug.LogError($"{TAG} Ошибка подключения");
    }
}