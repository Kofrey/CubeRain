using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Cube : PooledObject
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _originalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color _activatedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
    [SerializeField] private float _minDeactivationTimer = 3.0f;
    [SerializeField] private float _maxDeactivationTimer = 5.0f;

    private bool _isActivated = false;

    private void OnCollisionEnter(Collision other) 
    {
        if(!_isActivated && other.gameObject.TryGetComponent<Platform>(out _))
        {
            _isActivated = true;
            _renderer.material.color = _activatedColor;
            StartCoroutine(WaitForRelease());
        }
    }
     
    private void Awake()
    {
        if(_renderer == null)
            _renderer = this.GetComponent<Renderer>();
    }

    private void OnEnable() 
    {
        _isActivated = false;
        _renderer.material.color = _originalColor;
    }

    private IEnumerator WaitForRelease()
    {
        yield return new WaitForSeconds(UserUtils.GenerateRandomNumber(_minDeactivationTimer, _maxDeactivationTimer));
        Activate(); 
    }
}
