namespace DefaultNamespace
{
    public interface IPoolObject
    {
        public abstract void Activate();
        public abstract void Deactivate();
        public abstract bool IsActive();
    }
}