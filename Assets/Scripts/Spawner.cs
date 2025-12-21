using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private PooledObject _prefab;
    [SerializeField] private int _poolCapacity = 100;
    [SerializeField] private int _poolMaxSize = 200;

    protected ObjectPool<PooledObject> _pool;

    private int _spawnedObjectsNumber = 0;
    private int _instantiatedObjectsNumber = 0;

    public int ActiveCount => _pool.CountActive;
    public int SpawnedCount => _spawnedObjectsNumber;
    public int InstantiateCount => _instantiatedObjectsNumber;

    private void Awake()
    {
        _pool = new ObjectPool<PooledObject>(
        createFunc: () => Create(_prefab),
        actionOnGet: (PooledObject) => ActionOnGet(PooledObject),
        actionOnRelease: (PooledObject) => PooledObject.gameObject.SetActive(false),
        actionOnDestroy: (PooledObject) => OnObjectDestroy(PooledObject),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);
    }

    public PooledObject GetObject()
    {
        _spawnedObjectsNumber++;
        return _pool.Get();
    }

    protected virtual void ActionOnGet(PooledObject obj)
    {
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        obj.gameObject.SetActive(true);
    }

    protected virtual void OnObjectActivated(PooledObject obj) 
    {
        _pool.Release(obj); 
    }

    private PooledObject Create(PooledObject obj)
    {
        PooledObject newObj = Instantiate(obj);
        _instantiatedObjectsNumber++;
        newObj.Activated += OnObjectActivated;
        return newObj;
    }

    private void OnObjectDestroy(PooledObject obj) 
    {
        obj.Activated -= OnObjectActivated;
        Destroy(obj.gameObject);
    }
}
