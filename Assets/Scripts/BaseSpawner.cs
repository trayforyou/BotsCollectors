using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(PlayerInput))]
public class BaseSpawner : MonoBehaviour
{
    [SerializeField] private BasePreview _basePreviewPrefab;
    [SerializeField] private Base _basePrefab;
    [SerializeField] private Flag _flagPrefab;
    [SerializeField] private ResourcesHub _resourcesHub;
    [SerializeField] private UnitSpawner _unitSpawner;
    [SerializeField] private LayerMask _layerGround;
    [SerializeField] private LayerMask _layerBase;
    [SerializeField] private int _maxFlagPoolSize = 10;
    [SerializeField] private int _flagPoolSize = 5;

    private BasePreview _basePreview;
    private PlayerInput _playerInput;
    private float _rayDistance;
    private RaycastHit _hit;
    private ObjectPool<Flag> _flagPool;

    [SerializeField] private Base _targetBase;

    private void Awake()
    {
        _flagPool = new ObjectPool<Flag>
              (
            createFunc: () => Instantiate(_flagPrefab),
            actionOnGet: flag => GetNewFlag(flag),
            actionOnRelease: flag => ReleaseFlag(flag),
            actionOnDestroy: flag => Destroy(flag.gameObject),
            collectionCheck: true,
            defaultCapacity: _flagPoolSize,
            maxSize: _maxFlagPoolSize
            );
        _targetBase = null;
        _playerInput = GetComponent<PlayerInput>();
        _basePreview = Instantiate(_basePreviewPrefab);
        _rayDistance = 200;

        _basePreview.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _playerInput.MouseClicked += TrySetFlag;
        _playerInput.RayChanged += ReplaceBasePreview;
    }

    private void OnDisable()
    {
        _playerInput.MouseClicked -= TrySetFlag;
        _playerInput.RayChanged -= ReplaceBasePreview;
    }

    private void TrySetFlag(Ray ray)
    {
        if (_targetBase != null && _basePreview.CanBuild)
        {
            Flag tempFlag = _flagPool.Get();
            tempFlag.transform.position = _hit.point;

            _targetBase.SetFlag(tempFlag);
            _playerInput.RefreshRay(false);

            ResetState();
        }

        if (Physics.Raycast(ray, out _hit, _rayDistance, _layerBase.value))
            TrySetTargetBase();
    }

    private void ResetState()
    {
        _targetBase = null;
        _basePreview.gameObject.SetActive(false);
    }

    private void GetNewFlag(Flag flag)
    {
        flag.gameObject.SetActive(true);

        flag.Hided += _flagPool.Release;
        flag.ChangingOnBase += SpawnNewBase;
    }

    private void ReleaseFlag(Flag flag)
    {
        flag.Hided -= _flagPool.Release;
        flag.ChangingOnBase -= SpawnNewBase;

        flag.gameObject.SetActive(false);
    }

    private void SpawnNewBase(Flag flag)
    {
        flag.ChangingOnBase -= SpawnNewBase;

        Base tempBase = Instantiate(_basePrefab, flag.transform.position, Quaternion.identity);

        tempBase.SetParameters(_unitSpawner, _resourcesHub);
        flag.TransferBase(tempBase);
    }

    private void TrySetTargetBase()
    {
        if (_hit.collider.TryGetComponent(out _targetBase))
        {
            _playerInput.RefreshRay(true);
            _basePreview.gameObject.SetActive(true);
        }
    }

    private void ReplaceBasePreview(Ray ray)
    {
        if (Physics.Raycast(ray, out _hit, _rayDistance, _layerGround.value))
            _basePreview.transform.position = _hit.point;
    }
}