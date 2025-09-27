using System.Collections.Generic;
using UnityEngine;

public class Finder : MonoBehaviour
{
    [SerializeField] private Vector3 _searchArea;

    private Collider[] _colliders;
    private List<Resource> _resources = new List<Resource>();

    public List<Resource> FindResource(int targetLayer)
    {
        _resources.Clear(); 
        _colliders = Physics.OverlapBox(transform.position, _searchArea, Quaternion.identity, targetLayer);

        foreach (Collider collider in _colliders)
        {
            if (collider.gameObject.TryGetComponent(out Resource resource))
                _resources.Add(resource);
        }

        return _resources;
    }
}