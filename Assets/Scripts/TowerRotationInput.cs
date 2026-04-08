using UnityEngine;
using UnityEngine.InputSystem;

public class TowerRotationInput : MonoBehaviour
{
    [SerializeField] private InputActionReference pressAction;
    [SerializeField] private InputActionReference dragAction;
    [SerializeField] private float rotationSpeed = 0.2f;

    private bool isPressing;
    private Vector2 dragInput;

    private void OnEnable()
    {
        if (pressAction != null && pressAction.action != null)
        {
            pressAction.action.Enable();
            pressAction.action.performed += OnPress;
            pressAction.action.canceled += OnPress;
        }

        if (dragAction != null && dragAction.action != null)
        {
            dragAction.action.Enable();
            dragAction.action.performed += OnDrag;
            dragAction.action.canceled += OnDrag;
        }
    }

    private void OnDisable()
    {
        if (pressAction != null && pressAction.action != null)
        {
            pressAction.action.performed -= OnPress;
            pressAction.action.canceled -= OnPress;
            pressAction.action.Disable();
        }

        if (dragAction != null && dragAction.action != null)
        {
            dragAction.action.performed -= OnDrag;
            dragAction.action.canceled -= OnDrag;
            dragAction.action.Disable();
        }
    }

    private void OnPress(InputAction.CallbackContext context)
    {
        isPressing = context.ReadValueAsButton();
    }

    private void OnDrag(InputAction.CallbackContext context)
    {
        dragInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (!isPressing) return;

        transform.Rotate(0f, -dragInput.x * rotationSpeed * Time.deltaTime * 100f, 0f, Space.World);
    }
}