using System;
using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public event Action<PooledObject> Activated;

    public void Activate()
    {
        Activated?.Invoke(this);
    }
}
