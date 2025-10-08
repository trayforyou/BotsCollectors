using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ResourcesHub))]
public class Scaner : MonoBehaviour
{
    [SerializeField] private Vector3 _searchArea;
    [SerializeField] private LayerMask _targetLayer;

    private Collider[] _colliders;
    private List<Resource> _resources = new List<Resource>();

    public List<Resource> FindResource()
    {
        _resources.Clear(); 
        _colliders = Physics.OverlapBox(transform.position, _searchArea, Quaternion.identity, _targetLayer.value);

        foreach (Collider collider in _colliders)
        {
            if (collider.gameObject.TryGetComponent(out Resource resource))
                _resources.Add(resource);
        }

        return _resources;
    }
}