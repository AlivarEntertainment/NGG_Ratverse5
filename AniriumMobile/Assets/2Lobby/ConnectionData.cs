using UnityEngine;

public class ConnectionData : MonoBehaviour
{
    public static ConnectionData Instance { get; private set; }
    
    public string PlayerName { get; set; }
    public string ServerAddress { get; set; } = "localhost"; // или ввод с поля ввода
    public int Color { get; set; }

    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
