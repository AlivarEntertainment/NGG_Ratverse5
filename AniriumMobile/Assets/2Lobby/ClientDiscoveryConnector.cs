using UnityEngine;
using Mirror;
using Mirror.Discovery;
using TMPro;

public class ClientDiscoveryConnector : MonoBehaviour
    {
    [Header("Discovery")]
    public NetworkDiscovery networkDiscovery;

    [Header("UI")]
    public TMP_Text statusText;
    private bool isConnecting;
    private void OnEnable()
    {
        networkDiscovery.OnServerFound.AddListener(OnServerFound);
    }
    private void OnDisable()
    {
        networkDiscovery.OnServerFound.RemoveListener(OnServerFound);
    }
    public void FindServer()
    {
        isConnecting = false;
        if (NetworkClient.active)
        {
            Debug.LogWarning("[CLIENT] Уже подключён или подключается.");
            return;
        }
        statusText.text = "Поиск сервера...";
        Debug.Log("[CLIENT] Начинаем поиск сервера");
        networkDiscovery.StartDiscovery();
    }
    private void OnServerFound(ServerResponse response)
    {
        if (isConnecting)
            return;
        isConnecting = true;
        Debug.Log("[CLIENT] Сервер найден: " + response.uri);
        statusText.text = "Сервер найден! Подключение...";
        networkDiscovery.StopDiscovery();
        NetworkManager.singleton.StartClient(response.uri);
    }

}