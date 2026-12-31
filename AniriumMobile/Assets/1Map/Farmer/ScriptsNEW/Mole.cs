using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mole : MonoBehaviour
{   
    public MoleSpawner moleSpawner;
    public bool IsRotten;
    public Animator HammerAnim;
    public void Start()
    {
        Invoke(nameof(Die), 2);
    }
    public void OnMouseDown()
    {   
        HammerAnim.SetTrigger("Attack");
        HammerAnim.gameObject.transform.position = new Vector2(this.gameObject.transform.position.x, this.gameObject.transform.position.y - 2.3f);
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
    /*IEnumerator ReturnHammer()
    {
        yield return new WaitForSeconds(1f)
        HammerAnim.gameObject.transform.position = new Vector2(this.gameObject.transform.position.x, this.gameObject.transform.position.y - 2.3f);
    }*/
}
