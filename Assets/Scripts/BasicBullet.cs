using System;
using DefaultNamespace;
using UnityEngine;

public class BasicBullet : MonoBehaviour, IBullet, IPoolObject, IDisposable
{
    
    private float bulletDamage;
    private float bulletSpeed;
    private Vector2 bulletDirection;
    

    void Update()
    {
        Run();
    }

    public void Init(BulletData data, Vector2 direction)
    {
        bulletDamage = data.BulletDamage;
        bulletSpeed = data.BulletSpeed;
        
    }

    public void Spawn(Vector3 position, Vector2 direction)
    {
        transform.position = position;
        bulletDirection = direction.normalized;
    }

    public void Run()
    {
        transform.position += new Vector3(bulletDirection.x, bulletDirection.y, transform.position.z) * bulletSpeed * Time.deltaTime;
    }

    public void Activate()
    {
        transform.gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        transform.gameObject.SetActive(false);
    }

    public bool IsActive()
    {
        return transform.gameObject.activeSelf;
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }
}
