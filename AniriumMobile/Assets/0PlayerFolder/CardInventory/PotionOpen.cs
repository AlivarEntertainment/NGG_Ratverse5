using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class PotionOpen : NetworkBehaviour
{
    // Start is called before the first frame updatepublic GameObject ZoneToSpawn;
     public GameObject ZoneToSpawn;
    bool Spawned = false;
    public void OnEnable()
    {
        Spawned = false;
    }
    public void Start()
    {
        //base.Start();
        Spawned = false;
        StartCoroutine(SpawnWithTime());
        
        
    }
   [ClientRpc]
    public void RpcSpawnEffect()
    {
        if (ZoneToSpawn == null || Spawned == true)
        {
            Debug.LogWarning("Bubble effect prefab is not assigned!", this);
            return;
        }
        Spawned = true;
        // Создаём эффект в позиции зелья
        GameObject NewZone = Instantiate(ZoneToSpawn, transform.position, Quaternion.identity);
        //this.enabled = false;
        
        NetworkServer.Spawn( NewZone );
    }
    IEnumerator SpawnWithTime()
    {
        yield return new WaitForSeconds(1.3f);
        RpcSpawnEffect();
        Spawned = true;
    }

}
