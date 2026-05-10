using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float mouseSensitivity = 100f;

    private CharacterController cc;
    private Animator animator;
    private Vector3 velocity;
    private float xRotation = 0f;
    private Camera mainCam;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCam = Camera.main;
        Cursor.lockState = CursorLockMode.Locked; // fareyi kilitle
    }

    private void Update()
    {
        // Fare ile dönüş
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // Kamera yukarı aşağı bakar
        mainCam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Karakter yatayda döner
        transform.Rotate(Vector3.up * mouseX);

        // WASD hareketi
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        cc.Move(move * speed * Time.deltaTime);

        float currentSpeed = new Vector3(h, 0, v).magnitude;
        if (animator != null)
            animator.SetFloat("Speed", currentSpeed);

        if (cc.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }
}