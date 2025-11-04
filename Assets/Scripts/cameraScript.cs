using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;        // the lungs object
    public float rotationSpeed = 5f;
    public float zoomSpeed = 2f;
    public float minZoom = 2f;
    public float maxZoom = 10f;

    private float currentZoom = 5f;
    private float yaw = 0f;

    void Update()
    {
        // Rotate camera around target when right mouse button is held
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed;
        }

        // Zoom in/out with scroll wheel
        currentZoom -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

        // Update camera position
        transform.position = target.position - transform.forward * currentZoom;
        transform.LookAt(target.position);

        // Apply rotation
        transform.RotateAround(target.position, Vector3.up, yaw);
    }
}
