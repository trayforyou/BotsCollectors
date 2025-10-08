using System;
using UnityEngine;

public class Storage : MonoBehaviour
{
    private int _resourceCounter;

    public event Action<int> ValueChanged;
    public event Action<Resource> ResourceoLongerAvailable;

    private void Awake() =>
        _resourceCounter = 0;

    public void StockUpResource(Resource resource)
    {
        resource.Hide();
        ResourceoLongerAvailable?.Invoke(resource);
        _resourceCounter++;

        ValueChanged?.Invoke(_resourceCounter);
    }

    public void TakeResource(int value)
    {
        _resourceCounter -= value;
        ValueChanged?.Invoke(_resourceCounter);
    }
}
