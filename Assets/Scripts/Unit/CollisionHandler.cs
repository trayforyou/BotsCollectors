using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    public event Action<Collider> OutTriggered;
    public event Action<Collider> OnTriggered;

    private void OnTriggerEnter(Collider collider) => 
        OnTriggered?.Invoke(collider);

    private void OnTriggerExit(Collider collider) => 
        OutTriggered?.Invoke(collider);
}