using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnProcess : MonoBehaviour
{
    [SerializeField] private Spawner _bombSpawner;
    [SerializeField] private CubeRain _cubeSpawner;
    [SerializeField] private float _repeatRate = 0.15f;

    private void OnEnable()
    {
        _cubeSpawner.ReleaseObject += OnCubeReleased;
    }

    private void OnDisable() 
    {
        _cubeSpawner.ReleaseObject -= OnCubeReleased;
    }

    private void Start()
    {
        StartCoroutine(SpawnCubes(_repeatRate));
    }

    private void OnCubeReleased(Vector3 position)
    {
        PooledObject bomb = _bombSpawner.GetObject();
        bomb.transform.position = position;
    }

    private IEnumerator SpawnCubes(float time)
    {
        while(enabled)
        {
            _cubeSpawner.GetObject();
            yield return new WaitForSeconds(time);
        }
    }
}
