using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class CameraPoseDriver : MonoBehaviour
{
    [SerializeField] private InputAction lookAction;

    void OnEnable()
    {
        lookAction.Enable();
    }

    void OnDisable()
    {
        lookAction.Disable();
    }

    void Update()
    {
        if (XRSettings.isDeviceActive)
        {
            // XR device is active → let TrackedPoseDriver handle it
            return;
        }
        else
        {
            // Fallback: use mouse delta to rotate camera
            Vector2 delta = lookAction.ReadValue<Vector2>();
            transform.Rotate(Vector3.up, delta.x * 0.1f);
            transform.Rotate(Vector3.left, -delta.y * 0.1f);
        }
    }
}
