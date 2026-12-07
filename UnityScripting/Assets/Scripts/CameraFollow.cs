using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 focusOffset = new Vector3(0.0f, 0.8f, 0.0f);
    [SerializeField] private float distance = 10.0f;
    [SerializeField] private float pitch = 25.0f;
    [SerializeField] private float followSpeed = 8.0f;
    [SerializeField] private float orbitSpeed = 150.0f;
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float zoomSpeed = 4.0f;
    [SerializeField] private float minDistance = 4.0f;
    [SerializeField] private float maxDistance = 18.0f;
    [SerializeField] private float minPitch = -10.0f;
    [SerializeField] private float maxPitch = 65.0f;
    [SerializeField] private KeyCode recenterKey = KeyCode.R;

    private float yaw;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        if (Input.GetKeyDown(recenterKey))
        {
            yaw = target.eulerAngles.y;
            pitch = 25.0f;
            distance = 10.0f;
        }

        float deltaTime = Time.deltaTime;
        float horizontalOrbit = Input.GetAxisRaw("Camera Horizontal");
        float verticalOrbit = Input.GetAxisRaw("Camera Vertical");

        if (Input.GetMouseButton(1))
        {
            horizontalOrbit += Input.GetAxis("Mouse X") * mouseSensitivity;
            verticalOrbit -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        }

        float keyboardOrbit = 0.0f;
        if (Input.GetKey(KeyCode.E))
        {
            keyboardOrbit += 1.0f;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            keyboardOrbit -= 1.0f;
        }

        yaw += horizontalOrbit * orbitSpeed * deltaTime + keyboardOrbit * orbitSpeed * deltaTime;
        pitch = Mathf.Clamp(
            pitch + verticalOrbit * orbitSpeed * deltaTime,
            minPitch,
            maxPitch);
        distance = Mathf.Clamp(
            distance - Input.GetAxis("Mouse ScrollWheel") * zoomSpeed,
            minDistance,
            maxDistance);

        Vector3 focus = target.position + focusOffset;
        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0.0f);
        Vector3 desiredPosition = focus + orbit * (Vector3.back * distance);
        float followBlend = 1.0f - Mathf.Exp(-followSpeed * deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followBlend);
        transform.LookAt(focus);
    }

    public void SetTarget(Transform targetTransform)
    {
        target = targetTransform;
        SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 focus = target.position + focusOffset;
        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0.0f);
        transform.position = focus + orbit * (Vector3.back * distance);
        transform.LookAt(focus);
    }
}
