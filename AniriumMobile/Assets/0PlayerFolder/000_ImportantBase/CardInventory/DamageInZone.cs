using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageInZone : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private static DamageInZone instance;
    public void Awake()
    {   
        instance = this;
    }
    
    public bool IsOutsideCircleD(Vector3 position)
    {
        return Vector3.Distance(position, this.transform.position) < 5; 
    }
    public static bool IsInsideDamage_Static(Vector3 position)
    {
        return instance.IsOutsideCircleD(position);
    }
}
