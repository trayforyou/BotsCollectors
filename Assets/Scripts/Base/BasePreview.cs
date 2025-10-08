using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ColorChanger))]
public class BasePreview : MonoBehaviour
{
    private bool _canBuild;
    private ColorChanger _colorChanger;
    private HashSet<INotInteroperable> _interferingObjects = new HashSet<INotInteroperable>();

    public bool CanBuild => _canBuild;

    private void Awake()
    {
        _colorChanger = GetComponent<ColorChanger>();
        _canBuild = true;
    }

    private void OnTriggerEnter(Collider collider) => 
        AddIfNotInteroperable(collider);

    private void OnTriggerExit(Collider collider) => 
        RemoveIfNotInteroperable(collider);

    private void AddIfNotInteroperable(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out INotInteroperable interferingObject))
        {
            _interferingObjects.Add(interferingObject);
            ChangeState();
        }
    }

    private void RemoveIfNotInteroperable(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out INotInteroperable interferingObject))
        {
            _interferingObjects.Remove(interferingObject);
            ChangeState();
        }
    }

    private void ChangeState()
    {
        if (_canBuild != (_interferingObjects.Count == 0))
        {
            _canBuild = _interferingObjects.Count == 0;

            _colorChanger.ChangeState(_canBuild);
        }
    }
}