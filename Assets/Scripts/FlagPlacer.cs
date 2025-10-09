using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FlagPlacer : MonoBehaviour
{
    [SerializeField] private Flag _flag;

    private HashSet<INotInteroperable> _interferingObjects = new HashSet<INotInteroperable>();
    private ColorChanger _colorChanger;
    private bool _canBuild;

    private void Awake()
    {
        _colorChanger = _flag.GetOrAddComponent<ColorChanger>();
        _canBuild = true;
    }

    private void OnEnable()
    {
        _flag.TriggeredEnter += AddIfNotInteroperable;
        _flag.TriggeredExit += RemoveIfNotInteroperable;
    }

    private void OnDisable()
    {
        _flag.TriggeredEnter -= AddIfNotInteroperable;
        _flag.TriggeredExit -= RemoveIfNotInteroperable;
    }

    public bool TrySetBasePreview() =>
        _canBuild;

    public void SetNewPlace(Vector3 newPosition) =>
        _flag.transform.position = newPosition;

    public void Activate(bool value) =>
        _flag.gameObject.SetActive(value);

    public void SetBasePreview(BasePreview basePreview) => 
        basePreview.transform.position = _flag.transform.position;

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