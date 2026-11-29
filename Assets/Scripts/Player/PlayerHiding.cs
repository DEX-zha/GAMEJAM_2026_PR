using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

public class PlayerHiding : MonoBehaviour
{
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float placeDistance = 4f;
    [SerializeField] private string hiddenItemTag = "HiddenItem";
    [SerializeField] private string[] forbiddenSurfaces = { "Tree", "Plant", "Bush", "Hedge", "Grass", "Flower", "Reed", "Liane", "Lillypad", "Water", "Eau", "Cloud", "Ciel" };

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

        if (hit.collider.transform.IsChildOf(held.transform) || hit.collider.CompareTag("Player") || IsForbidden(hit.collider.transform))
            return;

        AInteractable interactable = hit.collider.GetComponentInParent<AInteractable>();
        if (interactable == held)
            return;
        Transform target = interactable != null ? interactable.transform : hit.collider.transform;

        playerInteraction.ReleaseHeldItem();

        Vector3 surfaceNormal = hit.normal.sqrMagnitude > 0.0001f ? hit.normal.normalized : Vector3.up;
        held.transform.rotation = Quaternion.FromToRotation(Vector3.up, surfaceNormal);
        held.transform.position = hit.point;

        Physics.SyncTransforms();
        Collider col = held.GetComponentInChildren<Collider>();
        if (col != null && col.enabled)
        {
            bool supportsClosestPoint = col is BoxCollider
                                     || col is SphereCollider
                                     || col is CapsuleCollider
                                     || (col is MeshCollider meshCollider && meshCollider.convex);

            if (supportsClosestPoint)
            {
                Vector3 probe = col.bounds.center - surfaceNormal * (col.bounds.size.magnitude + 1f);
                Vector3 contactPoint = col.ClosestPoint(probe);
                held.transform.position += hit.point - contactPoint;
            }
            else
            {
                Vector3 extents = col.bounds.extents;
                float offset = Mathf.Abs(surfaceNormal.x) * extents.x
                             + Mathf.Abs(surfaceNormal.y) * extents.y
                             + Mathf.Abs(surfaceNormal.z) * extents.z;
                Vector3 pivotToCenter = col.bounds.center - held.transform.position;
                held.transform.position = hit.point + surfaceNormal * offset - pivotToCenter;
            }

            Physics.SyncTransforms();
        }

        if (held.TryGetComponent(out Rigidbody rb))
            rb.isKinematic = true;

        if (!held.TryGetComponent(out StickToTarget sticky))
            sticky = held.gameObject.AddComponent<StickToTarget>();
        sticky.Stick(target, col, hit.collider);

        EventBus<ItemHiddenEvent>.Raise(new ItemHiddenEvent { item = held.gameObject });
    }

    public void SetControlsEnabled(bool enabled)
    {
        _input.Player.SetEnabled(enabled);
    }

    private bool IsForbidden(Transform surface)
    {
        for (Transform t = surface; t != null; t = t.parent)
            foreach (string word in forbiddenSurfaces)
                if (t.name.IndexOf(word, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
        return false;
    }
}
