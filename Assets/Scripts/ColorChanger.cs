using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;

    public void BecomeTransparent(float time)
    {
        StartCoroutine(TickTransparency(time));
    }

    public void ResetTransparency()
    {
        Color color = _renderer.material.color;
        color.a = 1f;
        _renderer.material.color = color;
    }

    private IEnumerator TickTransparency(float time)
    {
        while(enabled)
        {   
            Color color = _renderer.material.color;
            color.a = Mathf.MoveTowards(_renderer.material.color.a, 0f, Time.deltaTime / time);
            _renderer.material.color = color;
            yield return null;
        }
    }
}
