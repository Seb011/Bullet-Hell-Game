using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public Transform EFirePoint;
    public GameObject bulletPrefab;

    private float timer;

    public float bulletForce = 700f;

   

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        
        if(timer > 1)
        {
            timer = 0;
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, EFirePoint.position, EFirePoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(EFirePoint.up * bulletForce, ForceMode2D.Impulse);
    }
}
