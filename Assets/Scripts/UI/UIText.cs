using UnityEngine;
using TMPro;

public class UIText<T, N> : MonoBehaviour where T : Spawner<N> where N : MonoBehaviour
{
    [SerializeField] private TMP_Text _spawnedObjects;
    [SerializeField] private TMP_Text _created;
    [SerializeField] private TMP_Text _active;
    [SerializeField] private T _spawner;

    private void OnEnable()
    {
        _spawner.ValueChanged += OnValueChanged;
    }

    private void OnDisable()
    {
        _spawner.ValueChanged -= OnValueChanged;
    }

    private void OnValueChanged()
    {
        _spawnedObjects.text = _spawner.SpawnedCount.ToString();
        _created.text = _spawner.InstantiateCount.ToString();
        _active.text = _spawner.ActiveCount.ToString();
    }
}
