using UnityEngine;

public class Raycaster : MonoBehaviour
{
    private float _rayDistance;
    private RaycastHit _hit;
    private Ray _ray;

    private void Awake() => 
        _rayDistance = 200;

    public bool TryCastRay(Vector3 rayDirect, int layerMask)
    {
        _ray = Camera.main.ScreenPointToRay(rayDirect);

        return Physics.Raycast(_ray, out _hit, _rayDistance, layerMask);
    }

    public Collider GetHitCollider() =>
        _hit.collider;

    public Vector3 GetHitPoint(Vector3 rayDirect, int layerMask)
    {
        TryCastRay(rayDirect, layerMask);

        return _hit.point;
    }
}