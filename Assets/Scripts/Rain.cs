using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Rain : MonoBehaviour
{
    [SerializeField] private Cube _prefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private int _poolCapacity = 100;
    [SerializeField] private int _poolMaxSize = 200;
    [SerializeField] private float _repeatRate = 0.15f;
    [SerializeField] private float _rainSize = 15.0f;
    [SerializeField] private float _minDeactivationTimer = 3.0f;
    [SerializeField] private float _maxDeactivationTimer = 5.0f;

    private ObjectPool<Cube> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Cube>(
        createFunc: () => CreateCube(_prefab),
        actionOnGet: (Cube) => ActionOnGet(Cube),
        actionOnRelease: (Cube) => Cube.gameObject.SetActive(false),
        actionOnDestroy: (Cube) =>OnCubeDestroy(Cube),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);
    }

    private void Start()
    {
        InvokeRepeating(nameof(GetCube), 0.0f, _repeatRate);
    }

    private Cube CreateCube(Cube cube)
    {
        Cube newCube = Instantiate(cube);
        newCube.Activated += OnCubeActivated;
        return newCube;
    }

    private void ActionOnGet(Cube cube)
    {
        cube.transform.position = GetSpawnPoint();
        cube.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        cube.gameObject.SetActive(true);
    }

    private void GetCube()
    {
        _pool.Get();
    }

    private void OnCubeActivated(Cube cube) 
    {
        StartCoroutine(WaitForReleaseCube(cube));  
    }

    private IEnumerator WaitForReleaseCube(Cube cube)
    {
        yield return new WaitForSeconds(UserUtils.GenerateRandomNumber(_minDeactivationTimer, _maxDeactivationTimer));
        _pool.Release(cube); 
    }

    private void OnCubeDestroy(Cube cube) 
    {
        cube.Activated -= OnCubeActivated;
        Destroy(cube.gameObject);
    }

    private Vector3 GetSpawnPoint()
    {
        return new Vector3(transform.position.x + UserUtils.GenerateRandomNumber(-_rainSize, _rainSize), transform.position.y, transform.position.z + UserUtils.GenerateRandomNumber(-_rainSize, _rainSize));
    }
}
