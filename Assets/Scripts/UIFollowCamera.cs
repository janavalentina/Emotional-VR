using UnityEngine;

public class UIFollowCamera : MonoBehaviour
{
    public float maxDistance = 5f;      // Distance threshold
    public float uiDistance = 2f;       // How far in front of the camera to place the UI

    private Transform cameraTransform;

    void Start()
    {
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        // Measure distance between camera and UI
        float distance = Vector3.Distance(cameraTransform.position, transform.position);

        if (distance > maxDistance)
        {
            // Move UI in front of camera
            transform.position = cameraTransform.position + cameraTransform.forward * uiDistance;
        }

        // Make UI face the camera
        transform.LookAt(cameraTransform);
        transform.Rotate(0, 180, 0); // Flip if needed so it's not backwards
    }
}
