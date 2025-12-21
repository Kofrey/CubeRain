using UnityEngine;
using TMPro;

public class UIText<T, N> : MonoBehaviour where T : Spawner<N> where N : PooledObject
{
    [SerializeField] private TMP_Text _spawned;
    [SerializeField] private TMP_Text _created;
    [SerializeField] private TMP_Text _active;
    [SerializeField] private T _spawner;

    private void Update()
    {
        _spawned.text = _spawner.SpawnedCount.ToString();
        _created.text = _spawner.InstantiateCount.ToString();
        _active.text = _spawner.ActiveCount.ToString();
    }
}
