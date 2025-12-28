using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float movementSpeed = 5f;
    public float rotationSpeed = 5f;
    public Rigidbody2D rb;
    // public Camera cam;

    public TrailRenderer tr;

    Vector2 movement;
    // Vector2 mousePos;

 //   [Header("Dash Settings")]
 //   [SerializeField] float dashSpeed = 10f;
 //   [SerializeField] float dashDuration = 1f;
 //   [SerializeField] float dashCooldown = 1f;
    // bool isDashing;
    // bool canDash = true;

    private void Start()
    {
   //     canDash = true;
   //     rb = GetComponent<Rigidbody2D>();
    //    rb.isKinematic = true; // or rb.constraints = RigidbodyConstraints.FreezeAll;
    }
    

    // Update is called once per frame
    void Update()
    {
        

        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");

        Vector2 movementDirection = new Vector2(movement.x, movement.y);
        float inputMagnitude = Mathf.Clamp01(movementDirection.magnitude);
        movementDirection.Normalize();

        transform.Translate(movementDirection * movementSpeed * inputMagnitude * Time.deltaTime, Space.World);

        if (movementDirection != Vector2.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, movementDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
        }

     //   mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

     //   if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
     //   {
     //       StartCoroutine(Dash());
     //   }

     //   if (isDashing)
     //   {
     //        // Continue moving the player while dashing
     //   transform.Translate(movementDirection * dashSpeed * inputMagnitude * Time.deltaTime, Space.World);
     //   }

     //   else
     //   {
     //   transform.Translate(movementDirection * movementSpeed * inputMagnitude * Time.deltaTime, Space.World);
     //   }
    }

    

 //   private IEnumerator Dash()
 //   {
 //       canDash = false;
 //       isDashing = true;
 //       rb.velocity = new Vector2(movement.x * dashSpeed, movement.y * dashSpeed);
 //       yield return new WaitForSeconds(dashDuration);
 //       isDashing = false;

 //       yield return new WaitForSeconds(dashCooldown);
 //       canDash = true;
 //   }
 
}

