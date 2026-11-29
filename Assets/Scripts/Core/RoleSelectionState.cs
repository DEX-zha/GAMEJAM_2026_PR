using UnityEngine;

public class RoleSelectionState : IState
{
    // TODO: Debug uniquement, à remplacer par la confirmation du choix des rôles
    private const float DebugDuration = 5f;

    private readonly GameManager _gameManager;
    private float _timeRemaining;

    public RoleSelectionState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        _timeRemaining = DebugDuration;

        // TODO: Afficher l'UI de choix des rôles (quel joueur cache / quel joueur cherche)
        //_gameManager.GetUIManager().ShowMatchMakingMenu();
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
        // TODO: Réinitialiser les infos (scores, compteurs, objets)
        _gameManager.GetScoreManager().ResetScore();
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre la confirmation du choix des rôles
        _timeRemaining -= deltaTime;

        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new HidingState(_gameManager, _gameManager.GetHidingDuration()));
        }
    }

    public void Exit()
    {
        // TODO: Enregistrer les rôles sélectionnés
        // TODO: Fermer l'écran de choix des rôles
        //_gameManager.GetUIManager().ShowInGameHUD();
    }
}
