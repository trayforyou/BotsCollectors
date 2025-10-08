using System;
using System.Collections;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private Ray _ray;
    private float _delay;
    private Coroutine _coroutine;
    private WaitForSeconds _wait;

    public event Action<Ray> MouseClicked;
    public event Action<Ray> RayChanged;

    private void Awake()
    {
        _delay = 0.01f;
        _wait = new WaitForSeconds(_delay);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            MouseClicked?.Invoke(_ray);
        }
    }

    public void RefreshRay(bool isEnableRefreshing)
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        if (isEnableRefreshing)
            _coroutine = StartCoroutine(StartRefreshingRay());
    }

    private IEnumerator StartRefreshingRay()
    {
        Vector3 oldMousePosition = Input.mousePosition;

        while (enabled)
        {
            if (Input.mousePosition != oldMousePosition)
            {
                oldMousePosition = Input.mousePosition;
                _ray = Camera.main.ScreenPointToRay(oldMousePosition);

                RayChanged?.Invoke(_ray);
            }

            yield return _wait;
        }
    }
}