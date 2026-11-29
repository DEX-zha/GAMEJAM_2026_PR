using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

public class PlayerHunter : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float reachDistance = 4f;
    [SerializeField] private string hiddenItemTag = "HiddenItem";

    private PlayerInputActions _input;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _input = new PlayerInputActions();
        _input.Player.Hide.performed += OnFind;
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

        _input.Player.Hide.performed -= OnFind;
        _input.Dispose();
    }

    public void OnFind(InputAction.CallbackContext context)
    {
        if (!context.performed || cameraTransform == null)
            return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, reachDistance))
            return;

        AInteractable target = hit.collider.GetComponentInParent<AInteractable>();
        if (target == null || (!string.IsNullOrEmpty(hiddenItemTag) && !target.CompareTag(hiddenItemTag)))
            return;

        EventBus<ItemFoundEvent>.Raise(new ItemFoundEvent { item = target.gameObject });
        Debug.Log($"Hidden item found: {target.name}");

        Destroy(target.gameObject);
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
