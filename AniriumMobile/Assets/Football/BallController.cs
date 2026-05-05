using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class BallController : NetworkBehaviour
{   
    public Vector2 Direction;
    public Rigidbody2D rb;
    public void OnCollisionEnter2D(Collision2D Player)
    {
        if(Player.gameObject.tag == "Player")
        {
            Direction = transform.position - Player.gameObject.transform.position;
            CmdKickBall(Direction);
        }
    }
    [Command(requiresAuthority = false)] // requiresAuthority = false позволяет вызывать команду без владения объектом
    public void CmdKickBall(Vector2 force)
    {
        // Проверяем force на допустимость (защита от читеров)
        // ...
        rb.AddForce(force * 0.5f, ForceMode2D.Impulse);
        RpcKickBall(force);
    }
    [ClientRpc]
    public void RpcKickBall(Vector2 force)
    {
         rb.AddForce(force * 0.5f, ForceMode2D.Impulse);
    }
}
