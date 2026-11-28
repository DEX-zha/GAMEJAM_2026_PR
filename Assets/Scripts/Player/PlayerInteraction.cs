using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float interactDistance = 4f;
    [SerializeField] private float throwMultiplier = 1f;

    private PlayerInputActions _input;
    private IInteractable _currentHovered;
    private IInteractable _heldItem;
    private Vector3 _lastHoldPosition;
    private Vector3 _holdVelocity;

    public AInteractable GetHeldItem()
    {
        return (AInteractable)_heldItem;
    }

    public void ReleaseHeldItem()
    {
        DropHeldItem(false);
    }

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (holdPoint == null)
            holdPoint = cameraTransform;

        _input = new PlayerInputActions();
        _input.Player.Grab.performed += OnGrab;
        _input.Player.Grab.canceled += OnGrab;
        _input.Player.Interact.performed += OnInteract;
    }

    private void OnEnable()
    {
        _input.Player.Enable();
    }

    private void OnDisable()
    {
        _input.Player.Disable();
        DropHeldItem(false);
        ClearHover();
    }

    private void OnDestroy()
    {
        if (_input == null)
            return;

        _input.Player.Grab.performed -= OnGrab;
        _input.Player.Grab.canceled -= OnGrab;
        _input.Player.Interact.performed -= OnInteract;
        _input.Dispose();
    }

    private void Update()
    {
        if (_heldItem != null)
            return;

        IInteractable target = FindInteractable();
        if (target == _currentHovered)
            return;

        ClearHover();
        _currentHovered = target;
        _currentHovered?.OnHover();
    }

    private void LateUpdate()
    {
        if (_heldItem == null || holdPoint == null || Time.deltaTime <= 0.0001f)
            return;

        Vector3 instantVelocity = (holdPoint.position - _lastHoldPosition) / Time.deltaTime;
        _holdVelocity = Vector3.Lerp(_holdVelocity, instantVelocity, Mathf.Clamp01(Time.deltaTime * 15f));
        _lastHoldPosition = holdPoint.position;
    }

    public void OnGrab(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (_heldItem == null && _currentHovered != null && _currentHovered.CanGrab())
            {
                _heldItem = _currentHovered;
                ClearHover();
                _heldItem.OnGrab(holdPoint);
                _lastHoldPosition = holdPoint.position;
                _holdVelocity = Vector3.zero;
            }
        }
        else if (context.canceled)
        {
            DropHeldItem(true);
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (_heldItem != null)
        {
            if (_heldItem.CanInteract())
                _heldItem.OnInteract(true);
            return;
        }

        if (_currentHovered != null && _currentHovered.CanInteract())
            _currentHovered.OnInteract(false);
    }

    private IInteractable FindInteractable()
    {
        if (cameraTransform == null)
            return null;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            return hit.collider.GetComponentInParent<IInteractable>();

        return null;
    }

    private void DropHeldItem(bool throwWithVelocity)
    {
        if (_heldItem == null)
            return;

        if (throwWithVelocity)
            _heldItem.OnThrow(_holdVelocity * throwMultiplier);
        else
            _heldItem.OnDrop();

        _heldItem = null;
        _holdVelocity = Vector3.zero;
    }

    private void ClearHover()
    {
        if (_currentHovered != null)
            _currentHovered.OnHoverExit();

        _currentHovered = null;
    }
}
