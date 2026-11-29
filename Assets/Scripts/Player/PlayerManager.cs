using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerHiding playerHiding;
    [SerializeField] private PlayerHunter playerHunter;
    [SerializeField] private PlayerController playerController;

    private bool isHiding = true;

    private void Awake()
    {
        if (playerHiding == null)
            playerHiding = GetComponent<PlayerHiding>();

        if (playerHunter == null)
            playerHunter = GetComponent<PlayerHunter>();

        if (playerController == null)
            playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        SwitchPlayerMode(isHiding);
    }

    public void SwitchPlayerMode()
    {
        isHiding = !isHiding;
        SwitchPlayerMode(isHiding);
    }

    public void SwitchPlayerMode(bool hiding)
    {
        if (playerHiding != null)
            playerHiding.enabled = hiding;

        if (playerHunter != null)
            playerHunter.enabled = !hiding;
    }

    public void TeleportPlayer(Vector3 position)
    {
        if (playerController == null)
        {
            Debug.LogError($"[PlayerManager] playerController is missing on '{name}', cannot teleport the player.");
            return;
        }

        playerController.TeleportTo(position);
    }

    public void SetGameplayControlsEnabled(bool enabled)
    {
        if (playerHiding != null)
            playerHiding.SetControlsEnabled(enabled);

        if (playerHunter != null)
            playerHunter.SetControlsEnabled(enabled);

        if (playerController != null)
            playerController.SetControlsEnabled(enabled);
    }
}