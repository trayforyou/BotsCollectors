using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Finder))]
[RequireComponent(typeof(CountVisualizer))]
public class Base : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private List<Unit> _units = new List<Unit>();
    [SerializeField] private int _timeToResearch = 5;

    private CountVisualizer _countVisualizer;
    private Finder _finder;
    private List<Resource> _occupiedResources = new List<Resource>();
    private List<Unit> _freeUnits = new List<Unit>();
    private List<Resource> _resources = new List<Resource>();
    private WaitForSeconds _scanDelay;
    private Coroutine _coroutineFind;
    private Coroutine _coroutineTask;
    private int _resourcesStorage;

    private void Awake()
    {
        _scanDelay = new WaitForSeconds(_timeToResearch);
        _finder = GetComponent<Finder>();
        _countVisualizer = GetComponent<CountVisualizer>();
        _resourcesStorage = 0;

        _freeUnits.AddRange(_units);
    }

    private void OnEnable()
    {
        _coroutineFind = StartCoroutine(Find());
        _coroutineTask = StartCoroutine(GiveTask());
    }

    private void OnDisable()
    {
        if (_coroutineFind != null)
            StopCoroutine(_coroutineFind);

        if (_coroutineTask != null)
            StopCoroutine(_coroutineTask);
    }

    public void MakeUnitFree(Unit unit)
    {
        if (_freeUnits.Contains(unit) == false)
            _freeUnits.Add(unit);

        if (_resources.Count == 0)
            unit.GoBase();
    }

    public void StockUpResource(Resource resource)
    {
        resource.Hide();
        _occupiedResources.Remove(resource);

        _resourcesStorage++;

        _countVisualizer.ChangeValue(_resourcesStorage);
    }

    private IEnumerator Find()
    {
        while (enabled)
        {
            AddNewResources(_finder.FindResource(_targetLayer.value));

            yield return _scanDelay;
        }
    }

    private IEnumerator GiveTask()
    {
        int firstIndex = 0;

        while (enabled)
        {
            while (_resources.Count > 0 && _freeUnits.Count > 0)
            {
                _freeUnits[firstIndex].SetTarget(_resources[firstIndex]);

                if (_occupiedResources.Contains(_resources[firstIndex]) == false)
                {
                    TryAddToOccupiedResources(_resources[firstIndex]);
                    _resources[firstIndex].BecameFree += FreeResource;
                }

                _resources.RemoveAt(firstIndex);
                _freeUnits.RemoveAt(firstIndex);
            }

            yield return null;
        }
    }

    private void AddNewResources(List<Resource> resources)
    {
        foreach (Resource resource in resources)
        {
            if (_resources.Contains(resource) == false && _occupiedResources.Contains(resource) == false)
            {
                resource.GotBusy += ExcludeResource;
                _resources.Add(resource);
            }
        }
    }

    private void TryAddToOccupiedResources(Resource resource)
    {
        if (_occupiedResources.Contains(resource) == false)
            _occupiedResources.Add(resource);
    }

    private void FreeResource(Resource resource)
    {
        resource.BecameFree -= FreeResource;

            _occupiedResources.Remove(resource);

        if (_resources.Contains(resource) == false)
            _resources.Add(resource);
    }

    private void ExcludeResource(Resource resource)
    {
        resource.GotBusy -= ExcludeResource;

        _resources.Remove(resource);

        TryAddToOccupiedResources(resource);
    }
}