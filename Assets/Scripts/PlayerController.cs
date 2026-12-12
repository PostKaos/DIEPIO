using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Acceleration = 50f;
    public float Deceleration = 40f;
    public float TurnAcceleration = 150f;
    public float MaxSpeed = 8f;
    public Rigidbody2D rb;

    private Vector2 _moveInput;

    private void Update()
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