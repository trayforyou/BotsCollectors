using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Scaner))]
public class ResourcesHub : MonoBehaviour
{
    [SerializeField] private float _scanDelay;

    private Coroutine _coroutineFind;
    private Scaner _scaner;
    private HashSet<Resource> _occupiedResources = new HashSet<Resource>();
    private HashSet<Resource> _resources = new HashSet<Resource>();

    public bool IsEmpty => _resources.Count == 0;

    private void Awake() => 
        _scaner = GetComponent<Scaner>();

    private void OnEnable() => 
        _coroutineFind = StartCoroutine(AddNewResources());

    private void OnDisable()
    {
        if (_coroutineFind != null)
            StopCoroutine(_coroutineFind);
    }

    public Resource GetResource() =>
        OccupyFirstResource();

    public void ReleaseResource(Resource resource) =>
        _occupiedResources.Remove(resource);

    private Resource OccupyFirstResource()
    {
        Resource tempResource = _resources.FirstOrDefault();

        if (tempResource != null)
        {
            _resources.Remove(tempResource);
            _occupiedResources.Add(tempResource);
        }

        return tempResource;
    }

    private IEnumerator AddNewResources()
    {
        WaitForSeconds wait = new WaitForSeconds(_scanDelay);

        while (enabled)
        {
            _resources.UnionWith(_scaner.FindResource());
            _resources.ExceptWith(_occupiedResources);

            yield return wait;
        }
    }
}