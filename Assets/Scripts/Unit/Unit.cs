using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Collector))]
public class Unit : MonoBehaviour
{
    [SerializeField] private Base _base;

    private Resource _targetResource;
    private Mover _mover;
    private Collector _collector;
    private bool _isBased;

    public event Action<Unit,Resource> NotTakenCare;

    public bool IsBased => _isBased;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _collector = GetComponent<Collector>();
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (TryGetBase(collider))
            StayOnBase();
    }

    private void OnTriggerExit(Collider collider)
    {
        if (TryGetBase(collider))
            GoFromBase();
    }

    public void SetTarget(Resource resource)
    {
        _targetResource = resource;
        _collector.SetTarget(resource);

        _collector.Taked += GoBase;
        _mover.CameToPlace += ReturnResourceTask;

        _mover.RunTo(resource.transform.position);
    }

    public void GoBase()
    {
        _collector.Taked -= GoBase;
        _mover.CameToPlace -= ResetState;
        _collector.Stacked += ResetState;

        _mover.RunTo(_base.transform.position);
    }

    private void ReturnResourceTask()
    {
        _mover.CameToPlace -= ReturnResourceTask;
        NotTakenCare?.Invoke(this,_targetResource);
    }

    private void ResetState()
    {
        _collector.Stacked -= ResetState;
        _mover.CameToPlace -= ResetState;

        _mover.ResetState();
        _targetResource = null;
        _base.MakeUnitFree(this);
    }

    private bool TryGetBase(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<Base>(out _))
            return true;

        return false;
    }

    private void GoFromBase()
    {
        _isBased = false;

        if (_targetResource == null)
            GoBase();
    }

    private void StayOnBase()
    {
        _isBased = true;
        _collector.TryStockUp();
    }
}