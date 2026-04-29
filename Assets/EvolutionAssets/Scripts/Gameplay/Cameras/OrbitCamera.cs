using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Point to orbit around

    [Header("Settings")]
    public float distance = 5f;
    public float rotationSpeed = 100f;
    public float zoomSpeed = 2f;

    [Header("Limits")]
    public float minDistance = 2f;
    public float maxDistance = 10f;

    private float yaw;
    private float pitch = 20f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("OrbitCamera: Target is not assigned!");
            enabled = false;
            return;
        }

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        HandleInput();
        UpdatePosition();
    }

    void HandleInput()
    {
        // Mouse rotation (RMB)
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;
        }

        // Clamp pitch (avoid flipping)
        pitch = Mathf.Clamp(pitch, -20f, 80f);

        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    void UpdatePosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        transform.position = target.position + offset;

        // Always look at target
        transform.LookAt(target);
    }
}