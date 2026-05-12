using UnityEngine;

public class GravityController : MonoBehaviour
{
    [Header("Gravity Shift")]
    public float shiftCooldown = 0.3f;
    public float rotationSpeed = 8f;
    public float raycastDistance = 15f;
    public LayerMask surfaceMask = ~0;
    public KeyCode gravityShiftKey = KeyCode.E;

    [Header("Indicator")]
    public GameObject aimIndicatorPrefab;

    [Header("Safety")]
    public float fallRespawnY = -10f;
    public float ceilingRespawnY = 25f;
    public float horizontalBounds = 15f;
    public float safeDistance = 15f;

    private float lastShiftTime;
    private Quaternion targetRotation;
    private bool isRotating = false;
    private Camera playerCamera;
    private GameObject aimIndicator;
    private FirstPersonController fpsController;
    private Vector3 respawnPosition;
    private Vector3 originalGravity;
    private float farFromSafeTimer = 0f;

    public Vector3 CurrentGravityUp => -Physics.gravity.normalized;
    public bool IsRotating => isRotating;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
        fpsController = GetComponent<FirstPersonController>();

        if (aimIndicatorPrefab != null)
        {
            aimIndicator = Instantiate(aimIndicatorPrefab);
            aimIndicator.SetActive(false);
        }

        Physics.gravity = new Vector3(0, -9.81f, 0);
        respawnPosition = transform.position;
        originalGravity = Physics.gravity;
    }

    void Update()
    {
        HandleGravityShiftInput();
        UpdateAimIndicator();
        CheckSafety();

        if (isRotating)
        {
            Vector3 gravityUp = -Physics.gravity.normalized;
            Quaternion currentRot = transform.rotation;
            Vector3 currentForward = Vector3.ProjectOnPlane(currentRot * Vector3.forward, gravityUp).normalized;
            if (currentForward.sqrMagnitude < 0.001f)
                currentForward = Vector3.ProjectOnPlane(Vector3.forward, gravityUp).normalized;
            Quaternion target = Quaternion.LookRotation(currentForward, gravityUp);
            transform.rotation = Quaternion.Slerp(currentRot, target, rotationSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.rotation, target) < 0.05f)
            {
                transform.rotation = target;
                isRotating = false;
            }
        }
    }

    void HandleGravityShiftInput()
    {
        if (Input.GetKeyDown(gravityShiftKey) && Time.time - lastShiftTime > shiftCooldown)
        {
            if (TryShiftGravity())
                lastShiftTime = Time.time;
        }
    }

    bool TryShiftGravity()
    {
        if (playerCamera == null) return false;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(ray, 0.3f, out hit, raycastDistance, surfaceMask))
        {
            Vector3 surfaceNormal = hit.normal;
            float dot = Vector3.Dot(surfaceNormal, -Physics.gravity.normalized);
            if (dot > 0.85f) return false;

            Physics.gravity = -surfaceNormal * 9.81f;
            isRotating = true;
            farFromSafeTimer = 0f;

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                Vector3 standOffset = surfaceNormal * 1.0f;
                rb.MovePosition(hit.point + standOffset);
            }

            if (fpsController != null)
            {
                fpsController.ForceGrounded(transform.position);
            }

            return true;
        }

        return false;
    }

    void CheckSafety()
    {
        Vector3 p = transform.position;

        if (p.y < fallRespawnY || p.y > ceilingRespawnY ||
            Mathf.Abs(p.x) > horizontalBounds || Mathf.Abs(p.z) > horizontalBounds)
        {
            RespawnPlayer();
            return;
        }

        if (fpsController != null && !fpsController.IsGrounded)
        {
            float dist = Vector3.Distance(p, fpsController.LastGroundedPosition);
            if (dist > safeDistance)
            {
                farFromSafeTimer += Time.deltaTime;
                if (farFromSafeTimer > 1.5f)
                {
                    RespawnPlayer();
                }
            }
        }
        else
        {
            farFromSafeTimer = 0f;
        }
    }

    public void RespawnPlayer()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.position = respawnPosition;
        Physics.gravity = originalGravity;
        isRotating = false;
        lastShiftTime = 0f;
        farFromSafeTimer = 0f;
    }

    void UpdateAimIndicator()
    {
        if (aimIndicator == null || playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, raycastDistance, surfaceMask))
        {
            aimIndicator.SetActive(true);
            aimIndicator.transform.position = hit.point;
            aimIndicator.transform.rotation = Quaternion.LookRotation(hit.normal);

            float dot = Vector3.Dot(hit.normal, -Physics.gravity.normalized);
            Renderer r = aimIndicator.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = dot > 0.85f ? Color.red : Color.green;
            }
        }
        else
        {
            aimIndicator.SetActive(false);
        }
    }
}
