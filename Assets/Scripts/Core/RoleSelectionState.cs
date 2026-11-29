using UnityEngine;

public class RoleSelectionState : IState
{
    // TODO: Debug uniquement, à remplacer par la confirmation du choix des rôles

    private readonly GameManager _gameManager;

    private EventBinding<PendingNextEvent> _pendingNextEventBinding;

    public RoleSelectionState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        if (_pendingNextEventBinding == null)
        {
            _pendingNextEventBinding = new EventBinding<PendingNextEvent>(OnPendingNextEvent); 
        }
        EventBus<PendingNextEvent>.Register(_pendingNextEventBinding);
        _gameManager.GetUIManager().ShowRoleSelection();
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
        _gameManager.GetScoreManager().ResetScore();
    }

    public void OnPendingNextEvent(PendingNextEvent e)
    {
        _gameManager.ChangeState(new HidingState(_gameManager, _gameManager.GetHidingDuration()));
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre la confirmation du choix des rôles
    }

    public void Exit()
    {
        // TODO: Enregistrer les rôles sélectionnés
        // TODO: Fermer l'écran de choix des rôles
        EventBus<PendingNextEvent>.Deregister(_pendingNextEventBinding);
    }
}
