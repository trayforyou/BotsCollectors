using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Storage))]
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
    private Flag _flag;
    private Storage _storage;
    private Coroutine _coroutine;
    private Unit _unitForBuild;

    public bool IsFlag => _flag != null;

    private void Awake()
    {
        _unitForBuild = null;
        _isReadyForBuild = false;
        _flag = null;
        _unitCost = 3;
        _baseCost = 5;
        _storage = GetComponent<Storage>();
        ActivateTaskGiver();
    }

    private void OnEnable()
    {
        _storage.ResourceoLongerAvailable += ReleaseResource;
        _storage.ValueChanged += TrySpendResources;
    }

    private void OnDisable()
    {
        if(_coroutine != null)
            StopCoroutine( _coroutine );

        _storage.ResourceoLongerAvailable -= ReleaseResource;
        _storage.ValueChanged -= TrySpendResources;
    }

    public void StockUpResource(Resource resource) =>
        _storage.StockUpResource(resource);

    public void SetFlag(Flag flag)
    {
        if (_flag != null)
            _flag.Hide();

        _flag = flag;
    }

    public void SetFirstUnit(Unit unit)
    {
        if (_units.Count == 0)
            _units.Add(unit);
    }

    public void SetParameters(UnitSpawner unitSpawner, ResourcesHub resourcesHub)
    {
        _spawner = unitSpawner;
        _resourcesHub = resourcesHub;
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
        if (_flag != null && _isReadyForBuild == false)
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

    private void ReleaseResource(Resource resource) =>
        _resourcesHub.ReleaseResource(resource);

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
                    else if (_resourcesHub.IsEmpty == false)
                    {
                        tempResource = _resourcesHub.GetResource();

                        if (tempResource == null)
                            break;

                        unit.SetTarget(tempResource);
                    }
                }
            }

            if (_unitForBuild != null)
            {
                _units.Remove(_unitForBuild);

                Builder tempBuilder = _unitForBuild.GetOrAddComponent<Builder>();
                tempBuilder.SetFlag(_flag);

                _flag = null;
                _isReadyForBuild = false;
                _unitForBuild = null;
            }

            yield return delay;
        }
    }
}