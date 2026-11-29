public class RoleSelectionState : IState
{
    private readonly GameManager _gameManager;

    public RoleSelectionState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        // TODO: Afficher l'UI de choix des rôles (quel joueur cache / quel joueur cherche)
        // TODO: Désactiver les contrôles gameplay (déplacement, interaction, hide/hunter) pendant la sélection
        // TODO: Réinitialiser les infos (scores, compteurs, objets)
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre la confirmation du choix des rôles
        // TODO: Basculer sur le HidingState
    }

    public void Exit()
    {
        // TODO: Enregistrer les rôles sélectionnés
        // TODO: Fermer l'écran de choix des rôles
    }
}
