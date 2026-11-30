using UnityEngine;
using Mirror;

public class NetworkManagerDebugger : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("[DEBUG] NetworkManager Awake: " + gameObject.GetInstanceID());
    }
    private void Start()
    {
        Debug.Log("[DEBUG] NetworkManager Start");
        Debug.Log("[DEBUG] Singleton: " + (NetworkManager.singleton != null));
    }

    private void OnDestroy()
    {
        Debug.LogError("[DEBUG] NETWORK MANAGER DESTROYED!");
    }
}