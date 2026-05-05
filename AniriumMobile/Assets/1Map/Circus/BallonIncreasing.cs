using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallonIncreasing : MonoBehaviour
{
   public float AddZ;
   public Vector3 acceleration;
   public float CurrentColour = 1;
   public SpriteRenderer spriteRendere;
   public GameObject Balloon;
   public float Scaler = 1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        acceleration = Input.acceleration;

        if(acceleration.z < -1.3f)
        {
            AddZ++;
            CurrentColour -= 0.003921f;
            Scaler += 0.0156f;
            Balloon.gameObject.transform.localScale = new Vector3(Scaler, Scaler, Scaler); 
        }
        spriteRendere.color = new Color(1, CurrentColour, CurrentColour, 1);
    }
}
