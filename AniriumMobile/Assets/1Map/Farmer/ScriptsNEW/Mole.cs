using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mole : MonoBehaviour
{   
    public MoleSpawner moleSpawner;
    public bool IsRotten;
    public void Start()
    {
        Invoke(nameof(Die), 2);
    }
    public void OnMouseDown()
    {   
        if(IsRotten == true)
        {
            moleSpawner.TottalScore -= 5;
        }
        moleSpawner.TottalScore++;
        Destroy(transform.parent.gameObject);
    }
    void Die()
    {
        Destroy(transform.parent.gameObject);
    }
}
