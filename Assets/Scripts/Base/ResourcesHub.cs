using System.Collections.Generic;
using UnityEngine;

public class ResourcesHub : MonoBehaviour
{
    private HashSet<Resource> _resources = new HashSet<Resource>();

    private void OnDisable() => 
        UnsubscribeAll();

    public bool TryOccupy(Resource resource)
    {
        if (_resources.Contains(resource) == false)
        {
            resource.Hided += RemoveResource;
            _resources.Add(resource);

            return true;
        }

        return false;
    }

    private void RemoveResource(Resource resource)
    {
        resource.Hided -= RemoveResource;
        _resources.Remove(resource);
    }

    private void UnsubscribeAll()
    {
        foreach (Resource resource in _resources)
            resource.Hided -= RemoveResource;
    }
}