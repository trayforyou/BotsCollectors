using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ColorChanger : MonoBehaviour
{
    private MeshRenderer _renderer;
    private Material _material;
    private Color _defaultColor;
    private Color _wrongColor;

    private void Awake()
    {
        _renderer = GetComponent<MeshRenderer>();
        _material = _renderer.material;
        _defaultColor = _material.color;
        _wrongColor = Color.red;
    }

    public void ChangeState(bool status)
    {
        if (status)
            _material.color = _defaultColor;
        else
            _material.color = _wrongColor;
    }
}