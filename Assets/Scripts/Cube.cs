using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    private const string ActivatorTag = "Platform";

    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _originalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color _activatedColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    private bool _isActivated = false;

    public event Action<Cube> Activated;

    private void OnCollisionEnter(Collision other) 
    {
        if(!_isActivated && other.gameObject.CompareTag(ActivatorTag))
        {
            _isActivated = true;
            _renderer.material.color = _activatedColor;
            Activated?.Invoke(this);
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
}
