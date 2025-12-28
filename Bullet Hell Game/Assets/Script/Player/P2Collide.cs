using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P2Collide : MonoBehaviour
{
    public Player2Health player2Health;
    public float damage;
    
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player 2"))
        {
          Player2Health player2Health = collision.gameObject.GetComponent<Player2Health>();
            if (player2Health != null)
            {
                player2Health.TakeDamage(damage);
            }
        }
    }
}
