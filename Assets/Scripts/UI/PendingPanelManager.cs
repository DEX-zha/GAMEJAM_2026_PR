using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInputActions = global::PlayerInput;

public class PendingPanelManager : MonoBehaviour
{
    private PlayerInputActions _input;

    private void Awake()
    {
        _input = new PlayerInputActions();
        _input.Player.Jump.performed += OnNext;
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

        _input.Player.Jump.performed -= OnNext;
        _input.Dispose();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        EventBus<PendingNextEvent>.Raise(new PendingNextEvent());
    }

}