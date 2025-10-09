using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Scanner : MonoBehaviour
{
    [SerializeField] private Vector3 _searchArea;
    [SerializeField] private LayerMask _targetLayer;

    private HashSet<Resource> _resources = new HashSet<Resource>();
    private HashSet<Resource> _takenResources = new HashSet<Resource>();

    private bool TryFindResource()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position, _searchArea, Quaternion.identity, _targetLayer.value);

        foreach (Collider collider in colliders)
        {
            if (collider.gameObject.TryGetComponent(out Resource resource))
                _resources.Add(resource);
        }

        _resources.ExceptWith(_takenResources);

        if (_resources.Count == 0)
            return false;

        foreach (Resource resource in _resources)
            resource.Hided += RemoveResource;

        return true;
    }

    public Resource GetResource()
    {
        if (_resources.Count == 0 && TryFindResource() == false)
            return null;

        Resource tempResource = _resources.First();

        RemoveResource(tempResource);

        tempResource.Hided += RemoveFromTakenResource;
        _takenResources.Add(tempResource);

        return tempResource;
    }

    private void RemoveFromTakenResource(Resource resource)
    {
        resource.Hided -= RemoveFromTakenResource;

        _takenResources.Remove(resource);
    }

    private void RemoveResource(Resource resource)
    {
        resource.Hided -= RemoveResource;

        _resources.Remove(resource);
    }
}