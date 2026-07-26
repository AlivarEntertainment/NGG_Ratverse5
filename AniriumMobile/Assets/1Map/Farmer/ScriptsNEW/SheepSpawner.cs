using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SheepSpawner : MonoBehaviour
{
    // Start is called before the first frame update
    public int ShipCount;
    
    public GameObject SheepPrefab;
    
    void Start()
    {
        ShipCount = Random.Range(17, 35);
        for(int i =0; i<= ShipCount; i++)
        {
            int x = Random.Range(-14, 14);
            int y = Random.Range(-9, 17);
            Vector3 SpawnLocal = new Vector3(x, y, 0);
            GameObject Spawned = Instantiate(SheepPrefab, this.gameObject.transform);
            Spawned.transform.localPosition = SpawnLocal;
        }
    }

}
