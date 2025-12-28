using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveInput : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private float speed;
    [SerializeField] private float rotationSpeed;
    private Vector2 moveInputValue;

    private void OnMove(InputValue value)
    {
        moveInputValue = value.Get<Vector2>();
    }

    private void OnLook(InputValue value)
    {
        Vector2 lookInputValue = value.Get<Vector2>();
        float rotationAngle = Mathf.Atan2(lookInputValue.y, lookInputValue.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0, 0, rotationAngle * rotationSpeed);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void MoveLogicMethod()
    {
        Vector2 result = moveInputValue * speed;
        rb2D.velocity = result;
    }

    private void FixedUpdate()
    {
        MoveLogicMethod();
    }
}
