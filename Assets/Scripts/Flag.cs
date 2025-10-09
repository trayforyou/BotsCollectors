using System;
using UnityEngine;

[RequireComponent(typeof(ColorChanger))]
public class Flag : MonoBehaviour 
{
    public event Action<Collider> TriggeredExit;
    public event Action<Collider> TriggeredEnter;

    private void OnTriggerEnter(Collider collider) =>
        TriggeredEnter?.Invoke(collider);

    private void OnTriggerExit(Collider collider) =>
       TriggeredExit?.Invoke(collider);
}