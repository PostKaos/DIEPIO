using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Acceleration = 50f;
    public float Deceleration = 40f;
    public float MaxSpeed = 8f;
    public Rigidbody2D rb;

    private Vector2 _moveInput;

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        Debug.Log($"Input: x={x}, y={y}");
        
        _moveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    private void FixedUpdate()
    {
        if (_moveInput.sqrMagnitude > 0.01f)
        {
            rb.AddForce(_moveInput * Acceleration, ForceMode2D.Force);

            if (rb.linearVelocity.magnitude > MaxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * MaxSpeed;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, Deceleration * Time.deltaTime);
        }
    }
}
