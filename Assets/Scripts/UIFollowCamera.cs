using UnityEngine;

public class UIFollowCamera : MonoBehaviour
{
    public float maxDistance = 2f;      // Distance threshold
    public float uiDistance = 1f;       // How far in front of the camera to place the UI
    [Tooltip("Should the UI stay in place or stalk the camera?")] 
    public bool inPlace = false;
    public Vector3 adjustPosition;

    private Transform cameraTransform;

    void Start()
    {
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        if (!inPlace)
        {
            // Measure distance between camera and UI
            float distance = Vector3.Distance(cameraTransform.position, transform.position);

            if (distance > maxDistance)
            {
                // Move UI in front of camera
                transform.position = cameraTransform.position + cameraTransform.forward * uiDistance + adjustPosition;
            }
        }

        // Make UI face the camera
        transform.LookAt(cameraTransform);
        transform.Rotate(0, 180, 0); // Flip if needed so it's not backwards
    }
}
