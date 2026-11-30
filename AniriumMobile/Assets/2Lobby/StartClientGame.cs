using System.Collections;
using UnityEngine;
using Mirror;
using Mirror.Discovery;

public class StartClientGame : MonoBehaviour
{
    public UIControlls CanvasHead;
    private NetworkDiscovery networkDiscovery;
    private bool isConnecting;

    private IEnumerator Start()
    {
        // Ждём, пока Unity завершит загрузку сцены
        yield return null;

        if (NetworkManager.singleton == null)
        {
            Debug.LogError("[CLIENT] NetworkManager отсутствует!");
            Debug.LogError("1");
            yield break;
        }
        Debug.LogError("3");
        if (WebGLClientConnector.AutoDiscoveryMode)
        {   

            Debug.LogError("12");
            Debug.Log("[CLIENT] Запускаем Discovery");

            networkDiscovery = NetworkManager.singleton.GetComponent<NetworkDiscovery>();
            StartServerSearch();
            yield break;
            if (networkDiscovery == null)
            {
                Debug.LogError("[CLIENT] NetworkDiscovery отсутствует!");
                yield break;
            }
            // Настраиваем Discovery
            networkDiscovery.secretHandshake = DiscoverySettings.SecretHandshake;
            networkDiscovery.transport = NetworkManager.singleton.transport;


            Debug.LogError("2");
            networkDiscovery.OnServerFound.AddListener(OnServerFound12);
            Debug.LogError("3");
            networkDiscovery.StartDiscovery();
            Debug.LogError("44");
            //yield break;
        }
        else
        {   
            Debug.LogError("21" + ConnectionData.Instance.ServerAddress.ToString());
             // Ручное подключение
            NetworkManager.singleton.networkAddress =
            ConnectionData.Instance.ServerAddress;

            NetworkManager.singleton.StartClient();
        }
       
    }

    public void OnServerFound12(ServerResponse response)
    {   
        Debug.LogError("6");
        if (isConnecting)
            return;
        Debug.LogError("5");
        isConnecting = true;

        Debug.Log("[CLIENT] Найден сервер: " + response.uri);

        networkDiscovery.StopDiscovery();
        networkDiscovery.OnServerFound.RemoveListener(OnServerFound12);

        NetworkManager.singleton.StartClient(response.uri);

        Debug.Log("[CLIENT] Подключение к найденному серверу");
    }
    private void StartServerSearch()
    {
        NetworkDiscovery discovery =
            NetworkManager.singleton.GetComponent<NetworkDiscovery>();

        if (discovery == null)
        {
            Debug.LogError("[CLIENT] NetworkDiscovery не найден!");
            return;
        }

        discovery.secretHandshake =
            DiscoverySettings.SecretHandshake;

        discovery.transport = NetworkManager.singleton.transport;

        discovery.enableActiveDiscovery = true;

        // Автоматический broadcast
        discovery.BroadcastAddress = "";

        discovery.OnServerFound.RemoveListener(OnServerFound12);
        discovery.OnServerFound.AddListener(OnServerFound12);

        Debug.Log("[CLIENT] Запускаем поиск сервера");

        discovery.StartDiscovery();
    }
    private void OnDestroy()
    {
        if (networkDiscovery != null)
        {
            networkDiscovery.OnServerFound.RemoveListener(OnServerFound12);
            networkDiscovery.StopDiscovery();
        }
    }
}
/*using System.Collections;
using UnityEngine;
using Mirror;
using Mirror.Discovery;

public class StartClientGame : MonoBehaviour
{
    public UIControlls CanvasHead;

    private NetworkDiscovery networkDiscovery;
    private bool isConnecting = false;

    public void Start()
    {
        StartCoroutine(GameStarting());
        Debug.LogError("[CLIENT] Start");
    }

    IEnumerator GameStarting()
    {
        yield return new WaitForSeconds(0.5f);
         Debug.LogError("[CLIENT] 0,5");
        // АВТОМАТИЧЕСКОЕ ПОДКЛЮЧЕНИЕ
        if (WebGLClientConnector.AutoDiscoveryMode)
        {
            Debug.Log("[CLIENT] Запускаем поиск сервера");

            networkDiscovery =
                NetworkManager.singleton.GetComponent<NetworkDiscovery>();

            if (networkDiscovery == null)
            {
                Debug.LogError("[CLIENT] NetworkDiscovery не найден!");
                yield break;
            }

            networkDiscovery.OnServerFound.AddListener(OnServerFound);

            networkDiscovery.StartDiscovery();

            yield break;
        }
        Debug.LogError("[CLIENT] Old");
        // СТАРОЕ ПОДКЛЮЧЕНИЕ ПО IP
        NetworkManager.singleton.networkAddress =
            ConnectionData.Instance.ServerAddress;
         Debug.LogError("[CLIENT] DARA");


        Debug.Log(NetworkManager.singleton.networkAddress);
        
        NetworkManager.singleton.StartClient();

        Debug.Log("Success");
    }

    private void OnServerFound(ServerResponse response)
    {
        if (isConnecting)
            return;

        isConnecting = true;

        Debug.Log("[CLIENT] Найден сервер: " + response.uri);

        networkDiscovery.StopDiscovery();

        networkDiscovery.OnServerFound.RemoveListener(OnServerFound);

        WebGLClientConnector.AutoDiscoveryMode = false;

        NetworkManager.singleton.StartClient(response.uri);
    }
}*/