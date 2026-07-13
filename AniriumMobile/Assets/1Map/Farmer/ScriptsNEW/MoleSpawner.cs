using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class MoleSpawner : MonoBehaviour
{
    public Transform[] SpawnPoint;
    public GameObject MolePrefab;
    public GameObject RottenMole;
    public int TottalScore;
    public float MoleSpawnRate;
    public Transform thisTrans;
    public TextMeshPro ScoreText;
    
    public void Start()
    {
        StartCoroutine(SpawnMole());
    }
    public void FixedUpdate()
    {
        ScoreText.text = TottalScore.ToString();
    }
    IEnumerator SpawnMole()
    {   
        for(int i = 0; i <= 40; i++)
        {
            yield return new WaitForSeconds(MoleSpawnRate);
            if(MoleSpawnRate > 0.2f)
            {
                MoleSpawnRate -= 0.07f;
            }
            
            int CheckWhoToSpawn = Random.Range(0, 10);
            GameObject MollToCreate = MolePrefab;
            int PlaceToSpawn = Random.Range(0, SpawnPoint.Length);
            if(CheckWhoToSpawn == 2)
            {
                MollToCreate = RottenMole;
            }
            GameObject MoleG = Instantiate(MollToCreate, SpawnPoint[PlaceToSpawn].position, Quaternion.identity, thisTrans);
            Debug.Log(MollToCreate.name + PlaceToSpawn);
            Mole moleS = MoleG.GetComponentInChildren<Mole>();
            moleS.moleSpawner = this;
        }
        
        
    }
}
