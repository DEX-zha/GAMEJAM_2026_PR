using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerHiding playerHiding;
    [SerializeField] private PlayerHunter playerHunter;

    private bool isHiding = true;

    private void Awake()
    {
        if (playerHiding == null)
            playerHiding = GetComponent<PlayerHiding>();

        if (playerHunter == null)
            playerHunter = GetComponent<PlayerHunter>();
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
}