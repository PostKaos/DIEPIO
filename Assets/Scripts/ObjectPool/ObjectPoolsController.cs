using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

public class ObjectPoolsController : MonoBehaviour
{
    public BasicBulletsPool BasicBulletsPool;
    public BasicBullet Prefab;
    public BulletData  Data;
    public int Amount;

    
    private void Awake()
    {
        BasicBullet[] list = new BasicBullet[Amount];
        
        
        for (int i = 0; i < Amount; i++)
        {
            BasicBullet bullet = Instantiate(Prefab);
            bullet.Init(Data, Vector3.zero);
            bullet.Deactivate();
            
            list[i] = bullet;
        }
        
        BasicBulletsPool.Fill(list);
    }
}