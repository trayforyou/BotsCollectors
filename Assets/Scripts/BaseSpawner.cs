using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(PlayerInput))]
public class BaseSpawner : MonoBehaviour
{
    [SerializeField] private Base _basePrefab;
    [SerializeField] private BasePreview _basePreview;
    [SerializeField] private ResourcesHub _resourcesHub;
    [SerializeField] private UnitSpawner _unitSpawner;
    [SerializeField] private int _maxPoolSize = 10;
    [SerializeField] private int _poolSize = 5;

    private HashSet<Builder> _builders = new HashSet<Builder>();
    private ObjectPool<BasePreview> _poolPreview;

    private void Awake()
    {
        _poolPreview = new ObjectPool<BasePreview>
              (
            createFunc: () => Instantiate(_basePreview),
            actionOnGet: basePreview => basePreview.gameObject.SetActive(true),
            actionOnRelease: basePreview => basePreview.gameObject.SetActive(false),
            actionOnDestroy: basePreview => Destroy(basePreview.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolSize,
            maxSize: _maxPoolSize
            );
    }

    public BasePreview GetBasePreview() =>
        _poolPreview.Get();

    public void AddBuilder(Builder builder)
    {
        _builders.Add(builder);
        builder.CameToPlace += GetParametrsForNewBase;
    }

    private void GetParametrsForNewBase(Builder builder)
    {
        builder.CameToPlace -= GetParametrsForNewBase;

        BasePreview basePreview = builder.GetBasePreview();
        Unit unit = builder.GetUnit();

        builder.ResetParametrs();

        Create(basePreview, unit);
    }

    private void Create(BasePreview basePreview, Unit unit)
    {
        Base tempBase = Instantiate(_basePrefab, basePreview.transform.position, Quaternion.identity);

        _poolPreview.Release(basePreview);

        tempBase.SetParameters(_unitSpawner, _resourcesHub, unit);
    }
}