using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Finder))]
[RequireComponent(typeof(Storage))]
public class Base : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private List<Unit> _units = new List<Unit>();
    [SerializeField] private int _timeToResearch = 5;

    private Finder _finder;
    private Storage _storage;
    private List<Resource> _occupiedResources = new List<Resource>();
    private List<Resource> _resources = new List<Resource>();
    private List<Unit> _freeUnits = new List<Unit>();
    private WaitForSeconds _scanDelay;
    private Coroutine _coroutineFind;
    private Coroutine _coroutineTask;

    private void Awake()
    {
        _scanDelay = new WaitForSeconds(_timeToResearch);
        _finder = GetComponent<Finder>();
        _storage = GetComponent<Storage>();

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
        _storage.StockUpResource(resource);
        _occupiedResources.Remove(resource);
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
                _freeUnits[firstIndex].NotTakenCare += SkipResource;
                TryAddToOccupiedResources(_resources[firstIndex]);
                

                _resources.RemoveAt(firstIndex);
                _freeUnits.RemoveAt(firstIndex);
            }

            yield return null;
        }
    }

    private void SkipResource(Unit unit, Resource resource)
    {
        unit.NotTakenCare -= SkipResource;
        _occupiedResources.Remove(resource);
        MakeUnitFree(unit);
    }

    private void AddNewResources(List<Resource> resources)
    {
        foreach (Resource resource in resources)
        {
            if (_resources.Contains(resource) == false && _occupiedResources.Contains(resource) == false)
                _resources.Add(resource);
        }
    }

    private void TryAddToOccupiedResources(Resource resource)
    {
        if (_occupiedResources.Contains(resource) == false)
            _occupiedResources.Add(resource);
    }
}