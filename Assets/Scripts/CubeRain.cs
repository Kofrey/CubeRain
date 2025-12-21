using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CubeRain : Spawner
{
    [SerializeField] private float _minDeactivationTimer = 3.0f;
    [SerializeField] private float _maxDeactivationTimer = 5.0f;
    [SerializeField] private float _rainSize = 15.0f;

    public event Action<Vector3> ReleaseObject;

    protected override void ActionOnGet(PooledObject obj)
    {
        obj.gameObject.transform.position = GetSpawnPoint();
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        obj.gameObject.SetActive(true);
    }

    protected override void OnObjectActivated(PooledObject obj) 
    {
        StartCoroutine(WaitForRelease(obj));  
    }

    private IEnumerator WaitForRelease(PooledObject obj)
    {
        yield return new WaitForSeconds(UserUtils.GenerateRandomNumber(_minDeactivationTimer, _maxDeactivationTimer));
        Vector3 position = obj.transform.position;
        _pool.Release(obj); 
        ReleaseObject?.Invoke(position);
    }

    private Vector3 GetSpawnPoint()
    {
        return new Vector3(transform.position.x + UserUtils.GenerateRandomNumber(-_rainSize, _rainSize), transform.position.y, transform.position.z + UserUtils.GenerateRandomNumber(-_rainSize, _rainSize));
    }
}
