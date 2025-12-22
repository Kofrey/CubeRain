using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnProcess : MonoBehaviour
{
    [SerializeField] private BombSpawner _bombSpawner;
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private Exploder _exploder;
    [SerializeField] private float _repeatRate = 0.15f;
    [SerializeField] private float _rainSize = 15.0f;

    private void OnEnable()
    {
        _cubeSpawner.ReleaseObject += OnCubeReleased;
        _bombSpawner.ReleaseObject += OnBombRelease;
    }

    private void OnDisable() 
    {
        _cubeSpawner.ReleaseObject -= OnCubeReleased;
        _bombSpawner.ReleaseObject -= OnBombRelease;
    }

    private void Start()
    {
        StartCoroutine(SpawnCubes(_repeatRate));
    }

    private void OnBombRelease(PooledObject bomb)
    {
        Vector3 position = bomb.transform.position;
        float radius = (bomb as Bomb).Radius;
        float power = (bomb as Bomb).Power;
        _exploder.Explode(position, radius, power);
    }

    private void OnCubeReleased(PooledObject cube)
    {
        Bomb bomb = (Bomb)_bombSpawner.GetObject();
        bomb.transform.position = cube.transform.position;
    }

    private IEnumerator SpawnCubes(float time)
    {
        while(enabled)
        {
            Cube cube = _cubeSpawner.GetObject();
            cube.transform.position = GetCubeSpawnPoint();
            yield return new WaitForSeconds(time);
        }
    }

    private Vector3 GetCubeSpawnPoint()
    {
        float randomX = UserUtils.GenerateRandomNumber(-_rainSize, _rainSize);
        float randomY = UserUtils.GenerateRandomNumber(-_rainSize, _rainSize);
        return _cubeSpawner.transform.position + new Vector3(randomX, 0, randomY);
    }
}
