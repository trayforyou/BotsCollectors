using TMPro;
using UnityEngine;

public class CountVisualizer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    public void ChangeValue(int value) => 
        _text.text = value.ToString();
}