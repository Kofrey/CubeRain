using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner<N> : MonoBehaviour where N : MonoBehaviour
{
    [SerializeField] private N _prefab;
    [SerializeField] private int _poolCapacity = 100;
    [SerializeField] private int _poolMaxSize = 200;

    private ObjectPool<N> _pool;

    private int _spawnedObjectsNumber = 0;
    private int _instantiatedObjectsNumber = 0;

    public event Action<N> ReleaseObject;
    public event Action ValueChanged;

    public int ActiveCount => _pool.CountActive;
    public int SpawnedCount => _spawnedObjectsNumber;
    public int InstantiateCount => _instantiatedObjectsNumber;

    private void Awake()
    {
        _pool = new ObjectPool<N>(
        createFunc: () => Create(_prefab),
        actionOnGet: (N) => ActionOnGet(N),
        actionOnRelease: (N) => N.gameObject.SetActive(false), 
        actionOnDestroy: (N) => OnObjectDestroy(N),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);
    }

    public N GetObject()
    {
        _spawnedObjectsNumber++;
        ValueChanged?.Invoke();
        return _pool.Get();
    }

    private void ActionOnGet(N obj)
    {
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        obj.gameObject.SetActive(true);
    }

    private void OnObjectActivated(PooledObject obj) 
    {
        _pool.Release(obj as N); 
        ReleaseObject?.Invoke(obj as N);
    }

    private N Create(N obj)
    {
        N newObj = Instantiate(obj);
        _instantiatedObjectsNumber++;
        ValueChanged?.Invoke();
        (newObj as PooledObject).Activated += OnObjectActivated;
        return newObj;
    }

    private void OnObjectDestroy(N obj) 
    {
        (obj as PooledObject).Activated -= OnObjectActivated;
        Destroy(obj.gameObject);
    }
}
