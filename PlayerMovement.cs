using UnityEngine;



protected Animator animator;

protected override void Awake()
{
    base.Awake();
    animator = GetComponentInChildren<Animator>();
}


public class PlayerMovement : MonoBehaviour, IMovable
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float mouseSensitivity = 2f;

    public float Speed => moveSpeed;

    private Rigidbody rb;
    private bool isGrounded;
    private float rotationY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Motion blur'u kapat
        Application.targetFrameRate = 240;
        QualitySettings.vSyncCount = 0;
    }

    private void Update()
    {
        RotateWithMouse();
        HandleJump();

        if (animator != null)
        {
            float dist = player != null ?
                Vector3.Distance(transform.position, player.position) : 999f;
            float speed = dist < chaseRange ? 5f : 2f;
            animator.SetFloat("Speed", speed);
            animator.SetFloat("MotionSpeed", 1f);
            animator.SetBool("Grounded", true);
            animator.SetBool("Jump", false);
            animator.SetBool("FreeFall", false);
        }
    }


    private void FixedUpdate()
{
    Move();
    UpdateAnimator();
}

private void UpdateAnimator()
{
    if (animator == null) return;
    float speed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
    animator.SetFloat("Speed", speed);
    animator.SetFloat("MotionSpeed", 1f);
    animator.SetBool("Grounded", isGrounded);
    animator.SetBool("Jump", !isGrounded);
    animator.SetBool("FreeFall", !isGrounded);
}

    public void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Camera cam = Camera.main;
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = (forward * v + right * h).normalized;
        Vector3 velocity = direction * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        if (direction != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 10f * Time.fixedDeltaTime);
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void RotateWithMouse()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationY += mouseX;
    }

    public float GetRotationY() => rotationY;

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Ground") || col.gameObject.CompareTag("Wall"))
            isGrounded = true;
    }

    private void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
