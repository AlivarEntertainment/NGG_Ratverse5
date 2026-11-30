using UnityEngine;
using UnityEngine.SceneManagement;
using Mirror;
using TMPro;

public class WebGLClientConnector : MonoBehaviour
{
    public TMP_InputField IpText;
    public TMP_InputField playerName;
    public string ip;

    public static bool AutoDiscoveryMode = false;

    private void Start()
    {
        /*if (ConnectionData.Instance != null &&
            !string.IsNullOrEmpty(ConnectionData.Instance.PlayerName))
        {
            playerName.text = ConnectionData.Instance.PlayerName;
        }*/
    }

    // Подключение вручную
    public void OnStartButton()
    {
        ip = IpText.text;

        if (string.IsNullOrEmpty(ip) || ip == "127.0.0.1")
            return;

        AutoDiscoveryMode = false;

        ConnectionData.Instance.PlayerName = playerName.text;
        ConnectionData.Instance.ServerAddress = ip;

        Debug.Log("[CLIENT] Ручное подключение: " + ip);

        SceneManager.LoadScene(1);
    }

    // Автоматическое подключение
    public void OnAutoConnectButton()
    {
        AutoDiscoveryMode = true;
        SceneManager.LoadScene(1);

        ConnectionData.Instance.PlayerName = playerName.text;
        //ConnectionData.Instance.ServerAddress = "";

        Debug.Log("[CLIENT] Автоматический поиск");

        
    }

    public void OnSkinButtonClick(int SkinId)
    {
        ConnectionData.Instance.Color = SkinId;
    }

    public void OnEnterIpClick(string ButtonId)
    {
        ip += ButtonId;
        IpText.text = ip;
    }

    public void OnConnectionError()
    {
        Debug.LogError("[CLIENT] Ошибка подключения");
    }
}