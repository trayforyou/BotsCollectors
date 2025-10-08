using System;
using UnityEngine;

public class Flag : MonoBehaviour, ITargetable
{
    public event Action<Flag> Hided;
    public event Action<Flag> ChangingOnBase;
    public event Action<Base> ChangedOnBase;

    public void Hide() =>
        Hided?.Invoke(this);

    public void ChangeOnBase() =>
        ChangingOnBase?.Invoke(this);

    public void TransferBase(Base tempBase)
    {
        ChangedOnBase?.Invoke(tempBase);
        Hide();
    }
}