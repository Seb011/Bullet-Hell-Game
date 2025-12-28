using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float Health = 100f;
    public float maxHealth;
    public Image healthBar;

    private bool isDead;
    
    public GameManagerScript gameManager;
    // Start is called before the first frame update
    void Start()
    {
        maxHealth = Health;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(10); // Adjust the damage value as needed
            Destroy(other.gameObject); // Destroy the AI enemy ship
        }
    }


    // Update is called once per frame
    public void TakeDamage(float DamageAmount)
    {
        healthBar.fillAmount = Mathf.Clamp(Health / maxHealth, 0, 1);

        Health -= DamageAmount;
        
        if(Health <= -2 && !isDead)
        {
            isDead = true;
            gameManager.gameOver();
            gameObject.SetActive(false);
        }
    }
}
