using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.15f;

    private Vector3 _velocity = Vector3.zero;

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref _velocity,
            smoothTime,
            Mathf.Infinity,
            Time.fixedDeltaTime
        );
    }
}