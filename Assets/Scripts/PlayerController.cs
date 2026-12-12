using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Acceleration = 50f;
    public float Deceleration = 40f;
    public float TurnAcceleration = 150f;
    public float MaxSpeed = 8f;

    public float SpriteOffset = 0f;
    public float TurnSpeed = 1f;
    
    public Rigidbody2D rb;

    private Vector2 _moveInput;
    private Camera _cam;

    private void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        MovementUpdate();
        
        Vector3 mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        
        Vector2 direction = mouseWorld - transform.position;
        
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - SpriteOffset;

        float currentAngle = transform.eulerAngles.z;
        float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, Time.deltaTime * TurnSpeed);
        
        transform.rotation = Quaternion.Euler(0f, 0f, nextAngle);
    }

    private void MovementUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        _moveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    private void FixedUpdate()
    {
        Vector2 targetVelocity = _moveInput * MaxSpeed;
        float rate;

        if (_moveInput.sqrMagnitude < 0.01f)
        {
            rate = Deceleration;
        }
        else if (Vector2.Dot(rb.linearVelocity, _moveInput) < 0f)
        {
            rate = TurnAcceleration;
        }
        else
        {
            rate = Acceleration;
        }

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
    }
}