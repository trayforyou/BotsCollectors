using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 5;

    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Coroutine _coroutine;
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _direction;

    private void Awake() =>
        _rigidbody = GetComponent<Rigidbody>();

    public void RunTo(Transform transform)
    {
        _target = transform;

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
            _direction = (_target.position - transform.position).normalized;
            _rigidbody.AddForce(_direction * _speed);

            yield return null;
        }
    }
}