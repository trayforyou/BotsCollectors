using System;
using UnityEngine;

[RequireComponent(typeof(Unit))]
[RequireComponent(typeof(CollisionHandler))]
public class Collector : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private float _luggageHeight = 1.5f;

    private CollisionHandler _collisionHandler;
    private Resource _luggageResource;
    private Resource _targetResource;
    private Vector3 _underPosition;
    private Unit _unit;

    public event Action Taked;
    public event Action Stacked;

    private void Awake()
    {
        _luggageResource = null;
        _underPosition = Vector3.up * _luggageHeight;
        _unit = GetComponent<Unit>();
        _collisionHandler = GetComponent<CollisionHandler>();
    }

    private void OnEnable() => 
        _collisionHandler.Triggered += TryGetResource;

    private void OnDisable() => 
        _collisionHandler.Triggered -= TryGetResource;

    public void SetTarget(Resource resource) =>
        _targetResource = resource;
   
    public void SetBase(Base newBase) => 
        _base = newBase;

    public void TryStockUp()
    {
        if (_luggageResource != null)
            StockUpResource();
    }

    private void TryGetResource(Collider collider)
    {
        if (collider.TryGetComponent(out Resource resource) && _luggageResource == null)
            TakeResource(resource);
    }

    private void StockUpResource()
    {
        _base.StockUpResource(_luggageResource);
        Stacked?.Invoke();
        _luggageResource = null;
        _targetResource = null;
    }

    private void TakeResource(Resource resource)
    {
        if (_targetResource == resource)
        {
            if (_unit.IsBased)
            {
                _base.StockUpResource(resource);
                _luggageResource = null;
                Taked?.Invoke();
            }
            else
            {
                _luggageResource = resource;
                resource.transform.SetParent(transform, true);
                resource.transform.localPosition = _underPosition;
                resource.Freeze();
                Taked?.Invoke();
            }
        }
    }
}