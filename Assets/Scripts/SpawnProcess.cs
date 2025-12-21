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
    }

    private void OnDisable() 
    {
        _cubeSpawner.ReleaseObject -= OnCubeReleased;
    }

    private void Start()
    {
        StartCoroutine(SpawnCubes(_repeatRate));
    }

    private void OnCubeReleased(Cube cube)
    {
        Bomb bomb = _bombSpawner.GetObject();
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
        return _cubeSpawner.transform.position + new Vector3(UserUtils.GenerateRandomNumber(-_rainSize, _rainSize), 0, UserUtils.GenerateRandomNumber(-_rainSize, _rainSize));
    }
}
