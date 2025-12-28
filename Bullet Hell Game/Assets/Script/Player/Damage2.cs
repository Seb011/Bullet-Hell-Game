using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage2 : MonoBehaviour
{
    public Player2Health p2Health;
    public float damage;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player 2"))
        {
          Player2Health player2Health = collision.gameObject.GetComponent<Player2Health>();
            if (player2Health != null)
            {
                player2Health.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
