using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Storage))]
[RequireComponent(typeof(Scanner))]
public class Base : MonoBehaviour, INotInteroperable
{
    [SerializeField] private List<Unit> _units = new List<Unit>();
    [SerializeField] private ResourcesHub _resourcesHub;
    [SerializeField] private SpawnPoint _unitSpawnpoint;
    [SerializeField] private UnitSpawner _spawner;
    [SerializeField] private float _delay;

    private bool _isReadyForBuild;
    private int _unitCost;
    private int _baseCost;
    private BasePreview _basePreview;
    private Storage _storage;
    private Scanner _scanner;
    private Coroutine _coroutine;
    private Builder _currentBuilder;
    private Unit _unitForBuild;

    public event Action<Base> SentBuilder;

    public bool IsHaveBasePreview => _basePreview != null;

    private void Awake()
    {
        _storage = GetComponent<Storage>();
        _scanner = GetComponent<Scanner>();

        _unitForBuild = null;
        _isReadyForBuild = false;
        _basePreview = null;

        _unitCost = 3;
        _baseCost = 5;

        ActivateTaskGiver();
    }

    private void OnEnable()
    {
        _storage.ValueChanged += TrySpendResources;
    }

    private void OnDisable()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _storage.ValueChanged -= TrySpendResources;
    }

    public void StockUpResource(Resource resource) =>
        _storage.StockUpResource(resource);

    public BasePreview GetBasePreview() =>
        _basePreview;

    public void SetTargetForBuild(BasePreview basePreview) =>
        _basePreview = basePreview;

    public void SetFirstUnit(Unit unit)
    {
        if (_units.Count == 0)
        {
            _units.Add(unit);
            unit.SetBase(this);
        }
    }

    public void SetParameters(UnitSpawner unitSpawner, ResourcesHub resourcesHub, Unit unit)
    {
        _spawner = unitSpawner;
        _resourcesHub = resourcesHub;

        SetFirstUnit(unit);
    }

    public Builder GetBuilder()
    {
        Builder tempBuilder = _currentBuilder;
        _currentBuilder = null;

        return tempBuilder;
    }

    private void TrySpendResources(int value)
    {
        if (TryBuyBase(value) == false)
            TryBuyUnit(value);
    }

    private void TryBuyUnit(int value)
    {
        if (value >= _unitCost)
        {
            _storage.TakeResource(_unitCost);
            Unit tempUnit = _spawner.Create(_unitSpawnpoint);
            _units.Add(tempUnit);
            tempUnit.SetBase(this);
        }
    }

    private bool TryBuyBase(int value)
    {
        if (_basePreview != null && _isReadyForBuild == false)
        {
            if (value >= _baseCost)
            {
                _storage.TakeResource(_baseCost);
                _isReadyForBuild = true;
            }

            return true;
        }

        return false;
    }

    private void SendBuilder()
    {
        _units.Remove(_unitForBuild);

        _currentBuilder = _unitForBuild.GetOrAddComponent<Builder>();
        _currentBuilder.SetTarget(_basePreview);

        _basePreview = null;
        _isReadyForBuild = false;
        _unitForBuild = null;

        SentBuilder?.Invoke(this);
    }

    private void ActivateTaskGiver()
    {
        if (_coroutine == null)
            _coroutine = StartCoroutine(GiveAllTask());
    }

    private IEnumerator GiveAllTask()
    {
        Resource tempResource;
        WaitForSeconds delay = new WaitForSeconds(_delay);

        while (enabled)
        {
            foreach (Unit unit in _units)
            {
                if (unit.IsFree)
                {
                    if (_isReadyForBuild && _units.Count > 1)
                    {
                        _unitForBuild = unit;

                        break;
                    }
                    else
                    {
                        tempResource = TakeResource();

                        if (tempResource == null)
                            break;

                        unit.SetTarget(tempResource);
                    }
                }
            }

            if (_unitForBuild != null)
                SendBuilder();

            yield return delay;
        }
    }

    private Resource TakeResource()
    {
        Resource tempResource = null;
        bool CanTake = false;

        while (CanTake == false)
        {
            tempResource = _scanner.GetResource();

            if (tempResource == null)
                return null;

            CanTake = _resourcesHub.TryOccupy(tempResource);
        }

        return tempResource;
    }
}