using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Unit : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private float _luggageHeight = 1.5f;

    private Resource _luggageResource;
    private Resource _targetResource;
    private Mover _mover;
    private Vector3 _underPosition;
    private bool _isBased;

    public bool IsBased => _isBased;

    private void Awake()
    {
        _luggageResource = null;
        _underPosition = Vector3.up * _luggageHeight;
        _mover = GetComponent<Mover>();
    }

    private void OnTriggerEnter(Collider collider) =>
        CheckOnBase(collider);

    private void OnTriggerExit(Collider collider) =>
        CheckFromBase(collider);

    private void OnCollisionEnter(Collision collision) =>
        CheckOnResource(collision);

    public void SetTarget(Resource resource)
    {
        _targetResource = resource;

        _targetResource.GotBusy += ResetState;
        _mover.Completed += GoBase;

        _mover.RunTo(resource.transform.position);
    }

    public void GoBase()
    {
        _mover.Completed -= GoBase;

        _mover.RunTo(_base.transform.position);
    }

    private void ResetState()
    {
        _mover.ResetState();
        _targetResource = null;
        _base.MakeUnitFree(this);
    }

    private void ResetState(Resource resource)
    {
        if (resource != null)
            resource.GotBusy -= ResetState;

        ResetState();
    }

    private void CheckFromBase(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<Base>(out _))
        {
            _isBased = false;

            if (_targetResource == null)
                GoBase();
        }
    }

    private void CheckOnBase(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<Base>(out _))
        {
            _isBased = true;

            if (_luggageResource != null)
            {
                _base.StockUpResource(_luggageResource);
                _luggageResource = null;
                ResetState(_targetResource);
            }
        }
    }

    private void CheckOnResource(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Resource resource) && _luggageResource == null)
            TakeResource(resource);
    }

    private void TakeResource(Resource resource)
    {
        if (_targetResource != resource)
            _targetResource.Free();

        _targetResource.GotBusy -= ResetState;

        if (_isBased)
        {
            _base.StockUpResource(resource);
            ResetState(_targetResource);
            resource.Take();
        }
        else
        {
            _luggageResource = resource;
            resource.transform.SetParent(transform, true);
            resource.transform.localPosition = _underPosition;
            resource.Freeze();
            resource.Take();
            GoBase();
        }
    }
}