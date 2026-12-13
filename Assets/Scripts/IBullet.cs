using UnityEngine;

public interface IBullet
{
    public abstract void Init(BulletData data, Vector2 direction);
    public abstract void Run();
}
