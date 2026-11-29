using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float stepHeight = 0.3f;
    [SerializeField] private GameObject runEffect;

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float lookSensitivity = 150f;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float maxLookAngle = 80f;

    public float SpeedMultiplier { get; set; } = 1f;
    public float GravityScale { get; set; } = 1f;

    private Rigidbody _rb;
    private Collider _collider;
    private PlayerInputActions _input;

    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool _jumpPressed;
    private float _currentSpeed;
    private float _yaw;
    private float _pitch;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _rb.useGravity = false;
        _rb.constraints = RigidbodyConstraints.FreezeRotation;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _yaw = transform.eulerAngles.y;

        _input = new PlayerInputActions();
        _input.Player.Move.performed += OnMove;
        _input.Player.Move.canceled += OnMove;
        _input.Player.LookAround.performed += OnLookAround;
        _input.Player.LookAround.canceled += OnLookAround;
        _input.Player.Jump.performed += OnJump;
        _input.Player.Run.performed += OnRun;
        _input.Player.Run.canceled += OnRun;

        _currentSpeed = moveSpeed;
    }

    private void OnEnable() => _input.Player.Enable();

    private void OnDisable()
    {
        _input.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    public void SetControlsEnabled(bool enabled)
    {
        _input.Player.SetEnabled(enabled);
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
    }

    public void TeleportTo(Vector3 position)
    {
        transform.position = position;
        _rb.position = position;
        _rb.linearVelocity = Vector3.zero;
        Physics.SyncTransforms();
    }

    private void OnDestroy()
    {
        if (_input == null)
            return;

        _input.Player.Move.performed -= OnMove;
        _input.Player.Move.canceled -= OnMove;
        _input.Player.LookAround.performed -= OnLookAround;
        _input.Player.LookAround.canceled -= OnLookAround;
        _input.Player.Jump.performed -= OnJump;
        _input.Player.Run.performed -= OnRun;
        _input.Player.Run.canceled -= OnRun;
        _input.Dispose();
    }

    private void Update()
    {
        _yaw += _lookInput.x * lookSensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch - _lookInput.y * lookSensitivity * Time.deltaTime, -maxLookAngle, maxLookAngle);

        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void FixedUpdate()
    {
        Quaternion yawRotation = Quaternion.Euler(0f, _yaw, 0f);
        _rb.MoveRotation(yawRotation);

        Vector3 moveDir = yawRotation * new Vector3(_moveInput.x, 0f, _moveInput.y);
        Vector3 velocity = _rb.linearVelocity;

        velocity.x = moveDir.x * _currentSpeed * SpeedMultiplier;
        velocity.z = moveDir.z * _currentSpeed * SpeedMultiplier;

        bool grounded = IsGrounded();
        if (_jumpPressed && grounded && velocity.y <= 0.1f)
            velocity.y = jumpForce;
        else if (grounded && moveDir.sqrMagnitude > 0.01f && StepUp(moveDir.normalized))
            velocity.y = 0f;
        else if (grounded && velocity.y < 0f)
            velocity.y = 0f;
        else
            velocity.y -= gravity * GravityScale * Time.fixedDeltaTime;

        _jumpPressed = false;
        _rb.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        float radius = _collider.bounds.extents.x * 0.9f;
        float toFeet = transform.position.y - _collider.bounds.min.y;
        return Physics.SphereCast(transform.position, radius, Vector3.down, out _, toFeet - radius + 0.15f, ~0, QueryTriggerInteraction.Ignore);
    }

    private bool StepUp(Vector3 dir)
    {
        Vector3 feet = transform.position;
        feet.y = _collider.bounds.min.y + 0.05f;

        if (!Physics.Raycast(feet, dir, _collider.bounds.extents.x + 0.15f, ~0, QueryTriggerInteraction.Ignore))
            return false;

        Vector3 above = feet + dir * (_collider.bounds.extents.x + 0.2f) + Vector3.up * stepHeight;
        if (!Physics.Raycast(above, Vector3.down, out RaycastHit hit, stepHeight, ~0, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.7f)
            return false;

        _rb.position += Vector3.up * (hit.point.y - feet.y + 0.07f);
        return true;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 raw = context.ReadValue<Vector2>();
        _moveInput = raw.magnitude >= 0.15f ? Vector2.ClampMagnitude(raw, 1f) : Vector2.zero;
    }

    public void OnLookAround(InputAction.CallbackContext context)
    {
        Vector2 raw = context.ReadValue<Vector2>();

        if (context.control?.device is Mouse)
        {
            _yaw += raw.x * mouseSensitivity;
            _pitch = Mathf.Clamp(_pitch - raw.y * mouseSensitivity, -maxLookAngle, maxLookAngle);
            return;
        }

        _lookInput = raw.magnitude >= 0.2f ? raw : Vector2.zero;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            _jumpPressed = true;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _currentSpeed = runSpeed;
            if (runEffect != null)
                Destroy(Instantiate(runEffect, new Vector3(transform.position.x, _collider.bounds.min.y, transform.position.z), transform.rotation), 2f);
        }
        else if (context.canceled)
        {
            _currentSpeed = moveSpeed;
        }
    }
}
