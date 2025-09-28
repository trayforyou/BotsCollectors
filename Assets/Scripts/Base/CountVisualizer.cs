using TMPro;
using UnityEngine;

public class CountVisualizer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Storage _storage;

    private void OnEnable() => 
        _storage.ValueChanged += ChangeValue;

    private void OnDisable() =>
        _storage.ValueChanged -= ChangeValue;

    public void ChangeValue(int value) => 
        _text.text = value.ToString();
}