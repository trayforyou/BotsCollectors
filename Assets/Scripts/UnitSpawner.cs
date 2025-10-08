using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    private Unit _tempUnit;

    public Unit Create(SpawnPoint unitSpawnpoint)
    {
        _tempUnit = Instantiate(_unit);
        _tempUnit.transform.position = unitSpawnpoint.transform.position;

        return _tempUnit;
    }
}