using UnityEngine;

[RequireComponent(typeof(Raycaster))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(FlagPlacer))]
public class BuildingManager : MonoBehaviour
{
    [SerializeField] private LayerMask _layerGround;
    [SerializeField] private LayerMask _layerBase;
    [SerializeField] private BaseSpawner _baseSpawner;

    private PlayerInput _playerInput;
    private Raycaster _raycaster;
    private FlagPlacer _flagPlacer;
    private Base _targetBase;
    private Vector3 _pointPosition;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _raycaster = GetComponent<Raycaster>();
        _flagPlacer = GetComponent<FlagPlacer>();
    }

    private void OnEnable()
    {
        _playerInput.MouseClicked += TrySetTargetBase;
        _playerInput.MousePositionChanged += ChangeRay;
    }

    private void OnDisable()
    {
        _playerInput.MouseClicked -= TrySetTargetBase;
        _playerInput.MousePositionChanged -= ChangeRay;
    }

    private void ChangeRay(Vector3 direction)
    {
        _pointPosition = _raycaster.GetHitPoint(direction, _layerGround.value);
        _flagPlacer.SetNewPlace(_pointPosition);
    }

    private void TrySetTargetBase(Vector3 direction)
    {
        if (_targetBase == null && _raycaster.TryCastRay(direction, _layerBase.value))
        {
            Collider collider = _raycaster.GetHitCollider();

            if (collider.TryGetComponent(out Base newBase))
                _targetBase = newBase;

            _flagPlacer.Activate(true);
            _playerInput.RefreshMousePosition(true);
        }
        else if (_flagPlacer.TrySetBasePreview())
        {
            BasePreview basePreview;

            _playerInput.RefreshMousePosition(false);

            if (_targetBase.IsHaveBasePreview)
            {
                basePreview = _targetBase.GetBasePreview();
            }
            else
            {
                basePreview = _baseSpawner.GetBasePreview();
                _targetBase.SetTargetForBuild(basePreview);
                _targetBase.SentBuilder += TransferBuilder;
            }

            _flagPlacer.SetBasePreview(basePreview);
            _flagPlacer.Activate(false);
            _targetBase = null;
        }
    }

    private void TransferBuilder(Base targetBase)
    {
        targetBase.SentBuilder -= TransferBuilder;

        _baseSpawner.AddBuilder(targetBase.GetBuilder());
    }
}