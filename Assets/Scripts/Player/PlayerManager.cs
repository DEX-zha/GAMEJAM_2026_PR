using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerHiding playerHiding;
    [SerializeField] private PlayerHunter playerHunter;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerCrouch playerCrouch;

    private bool _isHiding = true;
    private bool _controlsEnabled;

    private void Awake()
    {
        if (playerHiding == null)
            playerHiding = GetComponent<PlayerHiding>();
        if (playerHunter == null)
            playerHunter = GetComponent<PlayerHunter>();
        if (playerController == null)
            playerController = GetComponent<PlayerController>();
        if (playerInteraction == null)
            playerInteraction = GetComponent<PlayerInteraction>();
        if (playerCrouch == null)
            playerCrouch = GetComponent<PlayerCrouch>();
    }

    public void SwitchPlayerMode()
    {
        SwitchPlayerMode(!_isHiding);
    }

    public void SwitchPlayerMode(bool hiding)
    {
        _isHiding = hiding;
        playerHiding.enabled = hiding;
        playerHunter.enabled = !hiding;
        SetGameplayControlsEnabled(_controlsEnabled);
    }

    public void TeleportPlayer(Vector3 position)
    {
        playerController.TeleportTo(position);
    }

    public void SetGameplayControlsEnabled(bool enabled)
    {
        _controlsEnabled = enabled;
        playerHiding.SetControlsEnabled(enabled && _isHiding);
        playerHunter.SetControlsEnabled(enabled && !_isHiding);
        playerController.SetControlsEnabled(enabled);
        playerInteraction.enabled = enabled;
        playerCrouch.enabled = enabled;
    }
}
