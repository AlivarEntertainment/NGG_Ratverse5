using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public static int CurrentStormDamage =2 ;
    public static int HealValue = 5;
    public static int DamageValue = 8;
    public PlayerMovement playerMovement;
    public int Health;
    void Start()
    {
        // Invoke the "LaunchProjectile" method after a 2-second delay, 
        // and then every 0.3 seconds repeatedly.
        InvokeRepeating(nameof(DamagePlayer), 2.0f, 2f);
    }

    void DamagePlayer()
    {   
        if(DamageCircle.IsOutsideCircle_Static(transform.position))
        {
            Health -= CurrentStormDamage;
            playerMovement.CanvasHead.slider.value = Health;
            Debug.Log("DamageZone"); 
            playerMovement.CanvasHead.slider.value = Health;
        }
        if(HealInZone.IsInsideHeal_Static(transform.position))
        {
            Health += HealValue;
            playerMovement.CanvasHead.slider.value = Health;
            Debug.Log("Healo"); 
            playerMovement.CanvasHead.slider.value = Health;
        }
        if(DamageInZone.IsInsideDamage_Static(transform.position))
        {
            Health -= DamageValue;
            Debug.Log("Damage"); 
            playerMovement.CanvasHead.slider.value = Health;
        }
        
    }
    
}
