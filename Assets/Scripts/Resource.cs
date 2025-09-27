using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Resource : MonoBehaviour
{
    private Rigidbody _rigidbody;

    public event Action<Resource> GotBusy;
    public event Action<Resource> BecameFree;
    public event Action<Resource> Hided;

    private void Awake() =>
        _rigidbody = GetComponent<Rigidbody>();

    public void Take() =>
        GotBusy?.Invoke(this);

    public void Freeze() =>
        _rigidbody.isKinematic = true;

    public void Hide() =>
      Hided?.Invoke(this);

    public void Free() =>
        BecameFree?.Invoke(this);

    public void Refresh()
    {
        gameObject.SetActive(false);
        transform.parent = null;
        _rigidbody.isKinematic = false;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.rotation = Quaternion.identity;
    }
}