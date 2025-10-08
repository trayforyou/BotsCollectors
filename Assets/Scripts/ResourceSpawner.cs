using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private List<SpawnPoint> _spawnpoints = new List<SpawnPoint>();
    [SerializeField] private int _countResources = 5;
    [SerializeField] private int _poolSize = 10;
    [SerializeField] private int _maxPoolSize = 20;
    [SerializeField] private float _delay = 1;
    [SerializeField] private Resource _prefabResource;

    private Coroutine _coroutine;
    private ObjectPool<Resource> _pool;

    private void Start()
    {
        _pool = new ObjectPool<Resource>(
            createFunc: () => Instantiate(_prefabResource),
            actionOnGet: resource => resource.gameObject.SetActive(true),
            actionOnRelease: resource => resource.Refresh(),
            actionOnDestroy: resource => Destroy(resource.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolSize,
            maxSize: _maxPoolSize
            );

        _coroutine = StartCoroutine(Create());
    }

    private void OnDisable()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private void HideResource(Resource resource)
    {
        resource.Hided -= HideResource;
        _pool.Release(resource);
    }

    private IEnumerator Create()
    {
        var wait = new WaitForSeconds(_delay);
        Resource resource;
        Vector3 targetPosition;
        int indexTargetPoint;


        while (enabled)
        {
            for (int i = 0; i < _countResources; i++)
            {
                resource = _pool.Get();
                resource.Hided += HideResource;
                indexTargetPoint = Random.Range(0, _spawnpoints.Count);
                targetPosition = _spawnpoints[indexTargetPoint].transform.position;
                resource.transform.position = targetPosition;

            }

            yield return wait;
        }
    }
}