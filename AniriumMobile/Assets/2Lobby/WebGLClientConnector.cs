// WebGLClientConnector.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using Mirror;
using TMPro;
public class WebGLClientConnector : MonoBehaviour
{   
    //public GameObject playerPrefab; // Назначьте в инспекторе
    public TMP_InputField IpText;
    public TMP_InputField playerName;
    //public GameObject CanvasDeactive;
    //public UIControlls CanvasHead;
    public string ip;
   // public string FinalAdress;
    private void Start()
    {
        // Автозаполнение последним именем (опционально)
        if (ConnectionData.Instance != null && !string.IsNullOrEmpty(ConnectionData.Instance.PlayerName))
        {
            playerName.text = ConnectionData.Instance.PlayerName;
        }
    }
    public void OnStartButton()
    {
        ip = IpText.text.ToString();
        if (!string.IsNullOrEmpty(ip) && ip != "127.0.0.1")
        {   
            //FinalAdress = ip;
            ConnectionData.Instance.PlayerName = playerName.text;
            ConnectionData.Instance.ServerAddress = ip;
            Debug.Log($"[CLIENT] Подключение к {ip}");
            SceneManager.LoadScene(1);
            //NetworkManager.singleton.networkAddress = ip;
            //NetworkManager.singleton.StartClient(); 
            //PlayerMovement playerMovement =  NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
            //CanvasHead.Player_Name = playerName.text.ToString();
            // Только клиент
            
            //CanvasDeactive.SetActive(false);
        }
        /*else if(ip == "127.0.0.1")
        {
            NetworkManager.singleton.networkAddress = ip;
            NetworkManager.singleton.StartHost();
            CanvasDeactive.SetActive(false);
        }*/

    }
    public void OnSkinButtonClick(int SkinId)
    {
        ConnectionData.Instance.Color = SkinId;
    }
    public void OnEnterIpClick(string ButtonId)
    {
        ip = ip + ButtonId;
        IpText.text = ip;   
    }
    public void OnConnectionError()
    {
    Debug.Log("WebGL: Connection failed!");
    // Здесь можно показать сообщение пользователю
    }
}