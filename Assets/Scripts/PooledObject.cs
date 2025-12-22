using UnityEngine;
using System;

public abstract class PooledObject : MonoBehaviour
{
    public event Action<PooledObject> Activated;

    protected void Activate()
    {
        Activated?.Invoke(this);
    }
}