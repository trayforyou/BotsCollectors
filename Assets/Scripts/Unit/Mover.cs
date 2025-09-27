using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _enoughDistance = 0.5f;
    [SerializeField] private float _speed = 5;

    private Rigidbody _rigidbody;
    private Coroutine _coroutine;
    private Vector3 _target;
    private Vector3 _direction;
    private bool _isNearTarget;

    public event Action Completed;

    private void Awake()
    {
        _isNearTarget = false;
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void RunTo(Vector3 target)
    {
        _target = target;

        ResetState();

        _coroutine = StartCoroutine(Run());
    }

    public void ResetState()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator Run()
    {
        _isNearTarget = false;

        while (_isNearTarget == false)
        {
            _direction = (_target - transform.position).normalized;
            _rigidbody.AddForce(_direction * _speed);

            if (transform.position.IsEnoughClose(_target, _enoughDistance))
            {
                _isNearTarget = true;

                Completed?.Invoke();
            }

            yield return null;
        }
    }
}