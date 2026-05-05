using Mirror;
using UnityEngine;

[RequireComponent(typeof(NetworkIdentity))]
public class NetworkParentSync : NetworkBehaviour
{
    // ✅ Работает во ВСЕХ версиях Mirror
    [SyncVar(hook = nameof(OnParentChanged))]
    private NetworkIdentity _parentIdentity;

    [Server]
    public void SetParent(GameObject newParent)
    {
        NetworkIdentity parentIdentity = newParent.GetComponent<NetworkIdentity>();
        if (parentIdentity != null)
        {
            // Сохраняем мировую позицию перед сменой родителя
            Vector3 worldPos = transform.position;
            transform.SetParent(newParent.transform);
            transform.position = worldPos;
            Debug.Log(newParent.name + worldPos);
            // Синхронизируем родителя
            _parentIdentity = parentIdentity;
        }
        else
        {
            Debug.LogWarning("Родитель должен иметь компонент NetworkIdentity!");
        }
    }

    // Вызывается автоматически на всех клиентах при изменении _parentIdentity
    private void OnParentChanged(NetworkIdentity oldParent, NetworkIdentity newParent)
    {
        if (isServer) return; // Сервер уже установил родителя
        
        if (newParent != null)
        {
            Vector3 worldPos = newParent.transform.position;
            transform.SetParent(newParent.transform);
            transform.position = worldPos;
            Debug.Log("GoodParent");
        }
        else
        {   
            transform.SetParent(null, worldPositionStays: true);
            Debug.Log("BaadParent");
        }
    }
}