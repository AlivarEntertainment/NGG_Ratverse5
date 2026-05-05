using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.InputSystem;
using TMPro;

public class Fishing : MonoBehaviour
{
    public PlayerMovement EnteredPlayer;
    public bool GoodCondition;
    public FisingSpot fisingSpot;
    
    private GameObject spawndeWaves;
    public void Start()
    {
        StartCoroutine(FishTime());
        EnteredPlayer = fisingSpot.playerMovement;
    }
    void FixedUpdate()
    {   
        Vector3 acceleration = Input.acceleration;
        //Quaternion guroScope = Input.gyro.attitude;
        EnteredPlayer.CanvasHead.accelaretionText.text = acceleration.ToString();
        //gyroscopeText.text = guroScope.ToString();

        if(GoodCondition && acceleration.z > 2.7f)
        {
            CatchFish();
        }
    }
    public IEnumerator FishTime()
    {
        for(int i = 0; i <= 10000; i++)
        {
            yield return new WaitForSeconds(Random.Range(3.0f, 10.0f));
            //Handheld.Vibrate();
            GoodCondition = true;
            spawndeWaves = Instantiate(fisingSpot.WavesObj, fisingSpot.SpawnWavesPos.position, Quaternion.identity);
            StartCoroutine(ChangeCondition());
        }
    }
    IEnumerator ChangeCondition()
    {
        yield return new WaitForSeconds(0.7f);
        Destroy(spawndeWaves.gameObject);
        GoodCondition = false;
    }
    public void CatchFish()
    {   
        Destroy(spawndeWaves.gameObject);
        Debug.Log("Catched");
        GoodCondition = false;
        EnteredPlayer.SpawnCard(1, null);
    }
}
