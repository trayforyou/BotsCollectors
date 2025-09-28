using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 5;

    private float _enoughDistance;
    private Rigidbody _rigidbody;
    private Coroutine _coroutine;
    private Vector3 _target;
    private Vector3 _direction;

    public event Action CameToPlace;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _enoughDistance = 1.5f;
    }

    public void RunTo(Vector3 target)
    {
        _target = target;

        ResetState();

        _coroutine = StartCoroutine(Run());
    }

    public void ResetState()
    {
        _rigidbody.velocity = Vector3.zero;

        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator Run()
    {

        while (enabled)
        {
            _direction = (_target - transform.position).normalized;
            _rigidbody.AddForce(_direction * _speed);

            if (transform.position.IsEnoughClose(_target, _enoughDistance))
                CameToPlace?.Invoke();

            yield return null;
        }
    }
}