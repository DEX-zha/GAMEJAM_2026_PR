using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

public class PlayerHiding : MonoBehaviour
{
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float placeDistance = 4f;
    [SerializeField] private string hiddenItemTag = "HiddenItem";

    private PlayerInputActions _input;

    private void Awake()
    {
        if (playerInteraction == null)
            playerInteraction = GetComponent<PlayerInteraction>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _input = new PlayerInputActions();
        _input.Player.Hide.performed += OnHide;
    }

    private void OnEnable()
    {
        _input.Player.Enable();
    }

    private void OnDisable()
    {
        _input.Player.Disable();
    }

    private void OnDestroy()
    {
        if (_input == null)
            return;

        _input.Player.Hide.performed -= OnHide;
        _input.Dispose();
    }

    public void OnHide(InputAction.CallbackContext context)
    {
        if (!context.performed || playerInteraction == null || cameraTransform == null)
            return;

        AInteractable held = playerInteraction.GetHeldItem();
        if (held == null)
            return;

        if (!string.IsNullOrEmpty(hiddenItemTag) && !held.CompareTag(hiddenItemTag))
            return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, placeDistance, ~0, QueryTriggerInteraction.Ignore))
            return;

        if (!string.IsNullOrEmpty(hiddenItemTag) && hit.collider.CompareTag(hiddenItemTag))
            return;

        if (hit.collider.transform.IsChildOf(held.transform))
            return;

        AInteractable target = hit.collider.GetComponentInParent<AInteractable>();
        if (target == null || target == held)
            return;

        playerInteraction.ReleaseHeldItem();

        held.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        held.transform.position = hit.point;

        Physics.SyncTransforms();
        Collider col = held.GetComponentInChildren<Collider>();
        if (col != null)
        {
            Vector3 extents = col.bounds.extents;
            float offset = Mathf.Abs(hit.normal.x) * extents.x
                         + Mathf.Abs(hit.normal.y) * extents.y
                         + Mathf.Abs(hit.normal.z) * extents.z;
            held.transform.position = hit.point + hit.normal * offset;
        }

        if (held.TryGetComponent(out Rigidbody rb))
            rb.isKinematic = true;

        if (!held.TryGetComponent(out StickToTarget sticky))
            sticky = held.gameObject.AddComponent<StickToTarget>();
        sticky.Stick(target.transform, col, hit.collider);
    }

    public void SetControlsEnabled(bool enabled)
    {
        if (_input == null)
            return;

        if (enabled)
            _input.Player.Enable();
        else
            _input.Player.Disable();
    }
}
