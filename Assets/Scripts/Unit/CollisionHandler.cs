using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    public event Action<Collider> TriggeredOut;
    public event Action<Collider> Triggered;

    private void OnTriggerEnter(Collider collider) => 
        Triggered?.Invoke(collider);

    private void OnTriggerExit(Collider collider) => 
        TriggeredOut?.Invoke(collider);
}