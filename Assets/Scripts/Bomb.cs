using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class Bomb : PooledObject
{
    [SerializeField] private ColorChanger _colorChanger;
    [SerializeField] private float _minDetonationTime = 2.0f;
    [SerializeField] private float _maxDetonationTime = 5.0f;
    [SerializeField] private float _explosionRadius = 40f;
    [SerializeField] private float _explosionPower = 2000f;


    public float Radius => _explosionRadius;
    public float Power => _explosionPower;

    private void OnEnable() 
    {
        _colorChanger.ResetTransparency();
        float time = UserUtils.GenerateRandomNumber(_minDetonationTime, _maxDetonationTime);
        _colorChanger.BecomeTransparent(time);
        StartCoroutine(WaitForDetonation(time));
    }

    private IEnumerator WaitForDetonation(float time)
    {
        yield return new WaitForSeconds(time);
        Activate();
    }
}
