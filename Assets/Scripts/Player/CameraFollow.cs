using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float distance = 8f;
    [SerializeField] private float height = 5f;
    [SerializeField] private float verticalAngle = 20f;

    private float rotationY;

    private void Start()
    {
        // Post processing / motion blur kapat
        rotationY = target != null ? target.eulerAngles.y : 0f;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationY += mouseX;

        Quaternion rotation = Quaternion.Euler(verticalAngle, rotationY, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        offset.y = Mathf.Abs(offset.y) + height * 0.3f;

        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }

    public float GetRotationY() => rotationY;
    public Quaternion GetCameraRotation() => Quaternion.Euler(0, rotationY, 0);
}
