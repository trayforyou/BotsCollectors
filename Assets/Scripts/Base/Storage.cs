using System;
using UnityEngine;

public class Storage : MonoBehaviour
{
    private int _resourceCounter;

    public event Action<int> ValueChanged;

    private void Awake() => 
        _resourceCounter = 0;

    public void StockUpResource(Resource resource)
    {
        resource.Hide();
        _resourceCounter++;

        ValueChanged?.Invoke(_resourceCounter);
    }
}
