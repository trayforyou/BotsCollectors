using UnityEngine;

[RequireComponent(typeof(Unit))]
[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(CollisionHandler))]
public class Builder : MonoBehaviour
{
    private Unit _unit;
    private CollisionHandler _collisionHandler;
    private Mover _mover;
    private Flag _targetFlag;

    private void Awake()
    {
        _targetFlag = null;
        _collisionHandler = GetComponent<CollisionHandler>();
        _unit = GetComponent<Unit>();
        _mover = GetComponent<Mover>();
    }

    public void SetFlag(Flag flag)
    {
        if(_targetFlag == null)
        {
            _targetFlag = flag;
            _unit.ClearBase();

            _collisionHandler.OnTriggered += TryBuildBase;
            _targetFlag.ChangedOnBase += SetNewBase;

            _mover.RunTo(flag.transform);
        }
    }

    private void TryBuildBase(Collider collider)
    {
        if (collider.TryGetComponent(out Flag flag) && flag == _targetFlag)
            flag.ChangeOnBase();
    }

    private void SetNewBase(Base newBase)
    {
        _collisionHandler.OnTriggered -= TryBuildBase;
        _targetFlag.ChangedOnBase -= SetNewBase;
        _unit.SetBase(newBase);
        newBase.SetFirstUnit(_unit);
        _targetFlag = null;
    }
}