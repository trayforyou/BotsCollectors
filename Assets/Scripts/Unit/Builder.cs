using System;
using UnityEngine;

[RequireComponent(typeof(CollisionHandler))]
[RequireComponent(typeof(Unit))]
[RequireComponent(typeof(Mover))]
public class Builder : MonoBehaviour
{
    private CollisionHandler _collisionHandler;
    private BasePreview _target;
    private Mover _mover;
    private Unit _unit;

    public event Action<Builder> CameToPlace;

    private void Awake()
    {
        _target = null;
        _collisionHandler = GetComponent<CollisionHandler>();
        _unit = GetComponent<Unit>();
        _mover = GetComponent<Mover>();
    }

    public void SetTarget(BasePreview basePreview)
    {
        if(_target == null)
        {
            _target = basePreview;
            _unit.ClearBase();

            _collisionHandler.Triggered += TryBuildBase;

            _mover.RunTo(_target.transform);
        }
    }

    public BasePreview GetBasePreview() =>
        _target;

    public Unit GetUnit() =>
        _unit;

    public void ResetParametrs()
    {
        _collisionHandler.Triggered -= TryBuildBase;
        _target = null;
    }

    private void TryBuildBase(Collider collider)
    {
        if (collider.TryGetComponent(out BasePreview basePreview) && basePreview == _target)
            CameToPlace?.Invoke(this);
    }
}