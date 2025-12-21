using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class Bomb : PooledObject
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _minDetonationTime = 2.0f;
    [SerializeField] private float _maxDetonationTime = 5.0f;
    [SerializeField] private float _explosionRadius = 40f;
    [SerializeField] private float _explosionPower = 2000f;
    [SerializeField] private float _minImpact = 0.01f;

    private void OnEnable() 
    {
        ResetTransparency();
        float time = UserUtils.GenerateRandomNumber(_minDetonationTime, _maxDetonationTime);
        StartCoroutine(WaitForDetonation(time));
    }

    private void Detonate()
    {
        Activate();

        Collider[] hits = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach(Collider hit in hits)
        {
            if(hit.transform.TryGetComponent<Rigidbody>(out Rigidbody hittedRigidbody))
            {
                Vector3 direction = hit.transform.position - transform.position;
                float distance = direction.sqrMagnitude;
                float impactPower = _explosionPower / distance ;

                if (impactPower > _minImpact)
                    hittedRigidbody.AddForce(direction * impactPower);
            }
        }
    }

    private IEnumerator WaitForDetonation(float time)
    {
        StartCoroutine(BecomeTransparent(time));
        yield return new WaitForSeconds(time);
        Detonate();
    }

    private IEnumerator BecomeTransparent(float time)
    {
        while(enabled)
        {   
            Color color = _renderer.material.color;
            color.a = Mathf.MoveTowards(_renderer.material.color.a, 0f, Time.deltaTime / time);
            _renderer.material.color = color;
            yield return null;
        }
    }

    private void ResetTransparency()
    {
        Color color = _renderer.material.color;
        color.a = 1f;
        _renderer.material.color = color;
    }
}
