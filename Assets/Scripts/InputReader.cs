using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    public event Action<Vector2> LeftMouseButtonPressed;
    public event Action LeftMouseButtonReleased;

    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
        {
            return;
        }

        Vector2 pointerWorldPosition = GetPointerWorldPosition(mouse);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            LeftMouseButtonPressed?.Invoke(pointerWorldPosition);
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            LeftMouseButtonReleased?.Invoke();
        }
    }

    public Vector2 GetPointerWorldPosition(Mouse mouse)
    {
        Vector2 pointerScreenPosition = mouse.position.ReadValue();
        return _camera.ScreenToWorldPoint(pointerScreenPosition);
    }
}
