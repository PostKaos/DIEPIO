using System;
using NUnit.Framework.Constraints;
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

    [Header("Camera")]
    private Vector2 _moveInput;
    private Camera _cam;


    [Header("Shooting")] 
    public ObjectPoolsController PoolsController;
    public float SpawnRate = 0.5f;
    public BulletData BulletData;
    public Transform ShootPoint;
    
    private bool _canShoot = true;
    private float _nextShotTime;
    private Vector2 _bodyToMouseDirection;
    
    private void Awake()
    {
        _cam = Camera.main;
        _nextShotTime = 0;
    }

    private void Update()
    {
        MovementUpdate();
        RotationUpdate();
        HandleShootingCooldown();
    }

    private void HandleShootingCooldown()
    {
        if (Input.GetMouseButton(0) && _nextShotTime <= Time.time)
        {
            _nextShotTime = Time.time + SpawnRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        BasicBullet bullet = PoolsController.BasicBulletsPool.Borrow();
        bullet.Spawn(ShootPoint.position, _bodyToMouseDirection);
    }

    private void RotationUpdate()
    {
        Vector3 mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        
        _bodyToMouseDirection = mouseWorld - transform.position;
        
        float targetAngle = Mathf.Atan2(_bodyToMouseDirection.y, _bodyToMouseDirection.x) * Mathf.Rad2Deg - SpriteOffset;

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