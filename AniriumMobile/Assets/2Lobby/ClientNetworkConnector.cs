// ClientNetworkConnector.cs
// ⚠️ ВАЖНО: повесь этот компонент на ОТДЕЛЬНЫЙ пустой GameObject в Scene1.
// НЕ на тот же объект, где NetworkManager!
using UnityEngine;
using UnityEngine.SceneManagement;
using Mirror;
using Mirror.Discovery;
using System.Collections;
using System.Net;
using System.Net.Sockets;

public class ClientNetworkConnector : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float discoveryTimeout = 10f;
    [SerializeField] private float connectionTimeout = 10f;
    [Tooltip("Индекс сцены меню (Scene0)")]
    [SerializeField] private int menuSceneIndex = 0;

    private NetworkDiscovery networkDiscovery;

    private bool connectInitiated;
    private bool connectionSucceeded;
    private bool returningToMenu;

    private Coroutine timeoutCoroutine;

    private const string TAG = "[ClientNet]";

    private void Start()
    {
        Debug.Log($"{TAG} Запуск подключения");

        if (NetworkManager.singleton == null)
        {
            Debug.LogError($"{TAG} NetworkManager не найден!");
            ReturnToMenu();
            return;
        }

        NetworkClient.OnConnectedEvent += OnClientConnected;
        NetworkClient.OnDisconnectedEvent += OnClientDisconnected;

        networkDiscovery =
            NetworkManager.singleton.GetComponent<NetworkDiscovery>();

        if (WebGLClientConnector.AutoDiscoveryMode)
        {
            StartAutoDiscovery();
        }
        else
        {
            StartManualConnection();
        }
    }

    private void OnDestroy()
    {
        NetworkClient.OnConnectedEvent -= OnClientConnected;
        NetworkClient.OnDisconnectedEvent -= OnClientDisconnected;

        if (timeoutCoroutine != null)
            StopCoroutine(timeoutCoroutine);

        if (networkDiscovery != null)
        {
            networkDiscovery.OnServerFound.RemoveListener(OnServerFound);

            networkDiscovery.StopDiscovery();
        }
    }

    // ==========================================
    // АВТОПОИСК
    // ==========================================

    private void StartAutoDiscovery()
    {
        if (networkDiscovery == null)
        {
            Debug.LogError($"{TAG} NetworkDiscovery не найден!");
            ReturnToMenu();
            return;
        }

        Debug.Log($"{TAG} Запуск поиска сервера");

        networkDiscovery.OnServerFound.AddListener(OnServerFound);

        networkDiscovery.StartDiscovery();

        timeoutCoroutine = StartCoroutine(DiscoveryTimeout());
    }

    private IEnumerator DiscoveryTimeout()
    {
        yield return new WaitForSeconds(discoveryTimeout);

        timeoutCoroutine = null;

        if (connectionSucceeded || connectInitiated)
            yield break;

        Debug.LogWarning($"{TAG} Хост не найден");

        ReturnToMenu();
    }

    private void OnServerFound(ServerResponse info)
    {
        if (connectInitiated || connectionSucceeded)
            return;

        if (info.uri == null)
        {
            Debug.LogWarning($"{TAG} Получен пустой URI");
            return;
        }

        Debug.Log($"{TAG} Хост найден: {info.uri}");

        connectInitiated = true;

        networkDiscovery.StopDiscovery();

        networkDiscovery.OnServerFound.RemoveListener(OnServerFound);

        if (timeoutCoroutine != null)
        {
            StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = null;
        }

        NetworkManager.singleton.StartClient(info.uri);

        timeoutCoroutine = StartCoroutine(ConnectionTimeout());
    }

    // ==========================================
    // РУЧНОЕ ПОДКЛЮЧЕНИЕ
    // ==========================================

    private void StartManualConnection()
    {
        if (ConnectionData.Instance == null ||
            string.IsNullOrEmpty(ConnectionData.Instance.ServerAddress))
        {
            Debug.LogError($"{TAG} IP не задан");
            ReturnToMenu();
            return;
        }

        string address = ConnectionData.Instance.ServerAddress;

        Debug.Log($"{TAG} Ручное подключение: {address}");

        connectInitiated = true;

        NetworkManager.singleton.networkAddress = address;

        NetworkManager.singleton.StartClient();

        timeoutCoroutine = StartCoroutine(ConnectionTimeout());
    }

    // ==========================================
    // ТАЙМАУТ ПОДКЛЮЧЕНИЯ
    // ==========================================

    private IEnumerator ConnectionTimeout()
    {
        yield return new WaitForSeconds(connectionTimeout);

        timeoutCoroutine = null;

        if (connectionSucceeded)
            yield break;

        Debug.LogWarning($"{TAG} Время подключения истекло");

        ReturnToMenu();
    }

    // ==========================================
    // СОБЫТИЯ MIRROR
    // ==========================================

    private void OnClientConnected()
    {
        Debug.Log($"{TAG} УСПЕШНО ПОДКЛЮЧЕН!");

        connectionSucceeded = true;

        WebGLClientConnector.AutoDiscoveryMode = false;

        if (timeoutCoroutine != null)
        {
            StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = null;
        }
    }

    private void OnClientDisconnected()
    {
        Debug.LogWarning($"{TAG} Клиент отключён");

        if (connectionSucceeded)
            return;

        ReturnToMenu();
    }

    // ==========================================
    // ВОЗВРАТ В МЕНЮ
    // ==========================================

    private void ReturnToMenu()
    {
        if (returningToMenu)
            return;

        returningToMenu = true;

        Debug.LogWarning($"{TAG} Возвращение в меню");

        if (timeoutCoroutine != null)
        {
            StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = null;
        }

        if (networkDiscovery != null)
        {
            networkDiscovery.OnServerFound.RemoveListener(OnServerFound);

            networkDiscovery.StopDiscovery();
        }

        if (NetworkManager.singleton != null)
        {
            if (NetworkManager.singleton.mode != NetworkManagerMode.Offline)
            {
                NetworkManager.singleton.StopClient();
            }
        }

        WebGLClientConnector.AutoDiscoveryMode = false;

        SceneManager.LoadScene(menuSceneIndex);
    }
}