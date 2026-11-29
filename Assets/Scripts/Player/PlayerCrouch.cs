using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

[RequireComponent(typeof(CapsuleCollider))]
public class PlayerCrouch : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float standHeight = 1.2f;
    [SerializeField] private float crouchHeight = 0.5f;
    [SerializeField] private float feetOffset = -1f;
    [SerializeField] private float eyeOffset = 0.12f;
    [SerializeField] private float cameraSmooth = 14f;

    private CapsuleCollider _collider;
    private PlayerInputActions _input;
    private bool _wantsCrouch;
    private bool _isCrouching;

    private void Awake()
    {
        _collider = GetComponent<CapsuleCollider>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _input = new PlayerInputActions();
        _input.Player.Crouch.performed += OnCrouch;
        _input.Player.Crouch.canceled += OnCrouch;

        SetHeight(standHeight);
        if (cameraTransform != null)
            cameraTransform.localPosition = new Vector3(0f, EyeHeight(), 0f);
    }

    private void OnEnable() => _input.Player.Enable();
    private void OnDisable() => _input.Player.Disable();

    private void OnDestroy()
    {
        if (_input == null)
            return;

        _input.Player.Crouch.performed -= OnCrouch;
        _input.Player.Crouch.canceled -= OnCrouch;
        _input.Dispose();
    }

    private void Update()
    {
        if (_wantsCrouch != _isCrouching && (_wantsCrouch || CanStand()))
        {
            _isCrouching = _wantsCrouch;
            SetHeight(_isCrouching ? crouchHeight : standHeight);
        }

        if (cameraTransform == null)
            return;

        Vector3 pos = cameraTransform.localPosition;
        pos.y = Mathf.Lerp(pos.y, EyeHeight(), 1f - Mathf.Exp(-cameraSmooth * Time.deltaTime));
        cameraTransform.localPosition = pos;
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        _wantsCrouch = context.performed;
    }

    private bool CanStand()
    {
        Vector3 start = transform.TransformPoint(0f, feetOffset + crouchHeight - _collider.radius, 0f);
        return !Physics.SphereCast(start, _collider.radius * 0.95f, Vector3.up, out _, standHeight - crouchHeight, ~0, QueryTriggerInteraction.Ignore);
    }

    private float EyeHeight()
    {
        return feetOffset + _collider.height - eyeOffset;
    }

    private void SetHeight(float height)
    {
        _collider.height = height;
        _collider.center = new Vector3(0f, feetOffset + height / 2f, 0f);
    }
}
