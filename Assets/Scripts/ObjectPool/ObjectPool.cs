using System;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;

public class ObjectPool<T> : MonoBehaviour where T : IPoolObject, IDisposable
{
    protected HashSet<T> BusyObjects = new HashSet<T>();
    protected Stack<T> FreeObjects = new Stack<T>();
    

    public void Fill(T[] preloadObjects)
    {
        BusyObjects = new HashSet<T>();
        FreeObjects = new Stack<T>(preloadObjects);
        
        Debug.Log(FreeObjects.Count);
    }

    public T Borrow()
    {
        T obj = FreeObjects.Pop();
        BusyObjects.Add(obj);
        obj.Activate();
        return obj;
    }

    public void Return(T obj)
    {
        BusyObjects.Remove(obj);
        FreeObjects.Push(obj);
        obj.Deactivate();
    }

    public void Dispose()
    {
        FreeObjects.Clear();
        FreeObjects.TrimExcess();
        BusyObjects.Clear();
        BusyObjects.TrimExcess();
    }
}
