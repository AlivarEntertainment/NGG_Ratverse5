using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealInZone : MonoBehaviour
{   
    private PlayerHealth playerHealth;
    private static HealInZone instance;
    public void Awake()
    {   
        instance = this;
    }
    
    public bool IsOutsideCircle(Vector3 position)
    {
        return Vector3.Distance(position, this.transform.position) < 3; 
    }
    public static bool IsInsideHeal_Static(Vector3 position)
    {
        return instance.IsOutsideCircle(position);
    }
}
