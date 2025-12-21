using UnityEngine;
using TMPro;

public class UITextUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text _spawned;
    [SerializeField] private TMP_Text _created;
    [SerializeField] private TMP_Text _active;
    [SerializeField] private Spawner _spawner;

    private void Update()
    {
        _spawned.text = _spawner.SpawnedCount.ToString();
        _created.text = _spawner.InstantiateCount.ToString();
        _active.text = _spawner.ActiveCount.ToString();
    }
}
