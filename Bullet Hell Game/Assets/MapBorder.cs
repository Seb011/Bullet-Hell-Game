using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapBorder : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the colliding object is one of the players
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Player 2"))
        {
            // Prevent the player from moving outside the playable area
            collision.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }
}
