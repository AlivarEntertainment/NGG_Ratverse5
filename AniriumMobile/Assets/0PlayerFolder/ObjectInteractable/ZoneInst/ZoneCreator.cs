using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class ZoneCreator : NetworkBehaviour
{   
    private GameObject EnteredRat;
    public GameObject ZoneSpawning;

   [Command(requiresAuthority = false)]
    public void CmdSpawnZone()
    {
        GameObject newObject = Instantiate(ZoneSpawning, transform.position, Quaternion.identity);
        NetworkServer.Spawn(newObject, connectionToClient); // Spawns and assigns authority
    }
    public void OnTriggerEnter2D(Collider2D other)
    {   
        if(other.gameObject.tag == "Player")
        {
            EnteredRat = other.gameObject;
            if(EnteredRat.gameObject.GetComponent<PlayerMovement>().isOwned)
            {
                Debug.Log("Local");
                CmdSpawnZone();
            }
        }
    }
}