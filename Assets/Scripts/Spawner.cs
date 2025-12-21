using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner<T> : MonoBehaviour where T : PooledObject
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _poolCapacity = 100;
    [SerializeField] private int _poolMaxSize = 200;

    private ObjectPool<T> _pool;

    private int _spawnedObjectsNumber = 0;
    private int _instantiatedObjectsNumber = 0;

    public event Action<T> ReleaseObject;

    public int ActiveCount => _pool.CountActive;
    public int SpawnedCount => _spawnedObjectsNumber;
    public int InstantiateCount => _instantiatedObjectsNumber;

    private void Awake()
    {
        _pool = new ObjectPool<T>(
        createFunc: () => Create(_prefab),
        actionOnGet: (T) => ActionOnGet(T),
        actionOnRelease: (T) => T.gameObject.SetActive(false),
        actionOnDestroy: (T) => OnObjectDestroy(T),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);
    }

    public T GetObject()
    {
        _spawnedObjectsNumber++;
        return _pool.Get();
    }

    private void ActionOnGet(T obj)
    {
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        obj.gameObject.SetActive(true);
    }

    private void OnObjectActivated(T obj) 
    {
        _pool.Release(obj); 
        ReleaseObject?.Invoke(obj);
    }

    private T Create(T obj)
    {
        T newObj = Instantiate(obj);
        _instantiatedObjectsNumber++;
        newObj.Activated += OnObjectActivated;
        return newObj;
    }

    private void OnObjectDestroy(T obj) 
    {
        obj.Activated -= OnObjectActivated;
        Destroy(obj.gameObject);
    }
}
