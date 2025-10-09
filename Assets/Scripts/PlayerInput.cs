using System;
using System.Collections;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private Coroutine _coroutine;
    private WaitForSeconds _wait;
    private float _delay;

    public event Action<Vector3> MouseClicked;
    public event Action<Vector3> MousePositionChanged;

    private void Awake()
    {
        _delay = 0.01f;
        _wait = new WaitForSeconds(_delay);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            MouseClicked?.Invoke(Input.mousePosition);
    }

    public void RefreshMousePosition(bool isEnableRefreshing)
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        if (isEnableRefreshing)
            _coroutine = StartCoroutine(StartRefreshingPosition());
    }

    private IEnumerator StartRefreshingPosition()
    {
        Vector3 oldMousePosition = Input.mousePosition;

        while (enabled)
        {
            if (Input.mousePosition != oldMousePosition)
            {
                oldMousePosition = Input.mousePosition;
                MousePositionChanged?.Invoke(oldMousePosition);
            }

            yield return _wait;
        }
    }
}