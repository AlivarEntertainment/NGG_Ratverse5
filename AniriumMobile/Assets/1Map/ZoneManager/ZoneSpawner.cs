using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class ZoneSpawner : NetworkBehaviour {
    public  DamageCircle damageCircle;
   public GameObject target;
    //public GameObject target;
   public GameObject instance;
   public Vector3 ZonePos;
    
    public void Start()
    {
       // CMD_SetTarget(instance, target, ZonePos);
       //damageCircle.enabled = false;
       //Invoke("EnableZoner_Client", 10f);
    }
    public void FixedUpdate()
    {
        if(target == null)
        {   
            damageCircle = transform.Find("ZoneStorm(Clone)").GetComponent<DamageCircle>();
            target = GameObject.FindWithTag("Target");
            
        }
    }
    
    public void enableZone()
    {
       // damageCircle.enabled = true;
        
    }
    
}
