using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 10f;
    public float jumpForce = 8f;
    public float groundCheckDistance = 0.6f;
    public float groundCheckRadius = 0.4f;
    public LayerMask groundMask = ~0;

    [Header("Look")]
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 90f;

    private Rigidbody rb;
    private Camera playerCamera;
    private float rotationX = 0f;
    private float rotationY = 0f;
    private bool isGrounded;
    private float lastGroundedTime;
    private Vector3 lastGroundedPosition;

    public bool IsGrounded => isGrounded;
    public Vector3 LastGroundedPosition => lastGroundedPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();

        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        if (playerCamera != null)
            playerCamera.clearFlags = CameraClearFlags.SolidColor;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        CheckGrounded();

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump");
        if (jumpPressed && (isGrounded || Time.time - lastGroundedTime < 0.15f))
        {
            Vector3 jumpDir = -Physics.gravity.normalized;
            rb.linearVelocity = Vector3.ProjectOnPlane(rb.linearVelocity, jumpDir);
            rb.AddForce(jumpDir * jumpForce, ForceMode.VelocityChange);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
        ApplyGravity();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -maxLookAngle, maxLookAngle);
        rotationY += mouseX;

        Vector3 gravityUp = -Physics.gravity.normalized;
        Quaternion yawRot = Quaternion.AngleAxis(rotationY, gravityUp);

        Vector3 forward = yawRot * Vector3.ProjectOnPlane(Vector3.forward, gravityUp).normalized;
        if (forward.sqrMagnitude < 0.001f)
            forward = yawRot * Vector3.ProjectOnPlane(Vector3.right, gravityUp).normalized;
        transform.rotation = Quaternion.LookRotation(forward, gravityUp);

        if (playerCamera != null)
        {
            Quaternion pitchRot = Quaternion.AngleAxis(rotationX, Vector3.right);
            playerCamera.transform.localRotation = pitchRot;
        }
    }

    void HandleMovement()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        if (Mathf.Abs(moveX) < 0.01f && Mathf.Abs(moveZ) < 0.01f)
            return;

        Vector3 gravityUp = -Physics.gravity.normalized;
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, gravityUp).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, gravityUp).normalized;

        Vector3 move = (forward * moveZ + right * moveX).normalized * speed;
        Vector3 velPerpendicular = Vector3.ProjectOnPlane(rb.linearVelocity, gravityUp);
        Vector3 velAlongGravity = Vector3.Project(rb.linearVelocity, gravityUp);

        rb.linearVelocity = Vector3.Lerp(velPerpendicular, move, 10f * Time.fixedDeltaTime) + velAlongGravity;
    }

    void ApplyGravity()
    {
        rb.AddForce(Physics.gravity, ForceMode.Acceleration);
    }

    void CheckGrounded()
    {
        Vector3 gravityDir = Physics.gravity.normalized;
        Vector3 origin = transform.position - gravityDir * 0.3f;
        RaycastHit hit;
        if (Physics.SphereCast(origin, groundCheckRadius, gravityDir, out hit, groundCheckDistance + 0.3f, groundMask))
        {
            isGrounded = true;
            lastGroundedTime = Time.time;
            lastGroundedPosition = transform.position;
        }
        else
        {
            isGrounded = false;
        }
    }

    public void ForceGrounded(Vector3 position)
    {
        isGrounded = true;
        lastGroundedTime = Time.time;
        lastGroundedPosition = position;
    }

    void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, -Physics.gravity.normalized) > 0.7f)
            {
                isGrounded = true;
                lastGroundedTime = Time.time;
                lastGroundedPosition = transform.position;
                break;
            }
        }
    }
}
