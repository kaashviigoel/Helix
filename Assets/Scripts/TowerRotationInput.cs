
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerRotationInput : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 15f;
    public InputActionReference rotationInput;
    void OnEnable() => rotationInput.action.Enable();
    void OnDisable() => rotationInput.action.Disable();

    void Update()
    {
        float rotationValue = rotationInput.action.ReadValue<float>();
        transform.Rotate(Vector3.up, rotationValue * rotationSpeed * Time.deltaTime, 0); 
        if(rotationValue!=0)
        Debug.Log($"Rotation Input: {rotationValue}");
    }
}
