using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Collector))]
[RequireComponent(typeof(CollisionHandler))]
public class Unit : MonoBehaviour
{
    [SerializeField] private Base _base;

    private Mover _mover;
    private Collector _collector;
    private CollisionHandler _collisionHandler;
    private bool _isBased;
    private bool _isFree;

    public bool IsBased => _isBased;
    public bool IsFree => _isFree;

    private void Awake()
    {
        _isFree = true;
        _collisionHandler = GetComponent<CollisionHandler>();
        _mover = GetComponent<Mover>();
        _collector = GetComponent<Collector>();
    }

    private void OnEnable()
    {
        _collisionHandler.OutTriggered += GoOut;
        _collisionHandler.OnTriggered += GoIn;
    }

    private void OnDisable()
    {
        _collisionHandler.OutTriggered -= GoOut;
        _collisionHandler.OnTriggered -= GoIn; 
    }

    public void ClearBase() =>
        _base = null;

    public void SetBase(Base newBase)
    {
        _base = newBase;
        _collector.SetBase(newBase);
    }

    public void SetTarget(Resource resource)
    {
        _collector.SetTarget((Resource)resource);
        _collector.Taked += GoBase;
        _isFree = false;
        _mover.RunTo(resource.transform);
    }

    public void GoBase()
    {
        _collector.Taked -= GoBase;
        _collector.Stacked += ResetState;

        _mover.RunTo(_base.transform);
    }

    private void GoIn(Collider collider)
    {
        if (TryGetBase(collider))
            StayOnBase();
    }

    private void GoOut(Collider collider)
    {
        if (TryGetBase(collider))
            GoFromBase();
    }

    private void ResetState()
    {
        _collector.Stacked -= ResetState;

        _mover.ResetState();
        _isFree = true;
    }

    private bool TryGetBase(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out Base collisionBase) && collisionBase == _base)
            return true;

        return false;
    }

    private void GoFromBase() =>
        _isBased = false;

    private void StayOnBase()
    {
        _isBased = true;
        _collector.TryStockUp();
    }
}