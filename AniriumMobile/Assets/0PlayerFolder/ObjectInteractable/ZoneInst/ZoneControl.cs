using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoneControl : MonoBehaviour
{   
    [SerializeField]private Vector3 TargetScale;
    public void Start()
    {
        StartCoroutine(ZoneKiller());
    }
    void FixedUpdate()
    {
        float step =  2 * Time.deltaTime; // calculate distance to move
        transform.localScale = Vector3.MoveTowards(transform.localScale, TargetScale, step);
    }
    IEnumerator ZoneKiller()
    {
        yield return new WaitForSeconds(3f);
        Debug.Log("Kill!");
        Destroy(this.gameObject);
    }
}
