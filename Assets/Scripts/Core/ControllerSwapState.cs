using UnityEngine;

public class ControllerSwapState : IState
{
    // TODO: Debug uniquement, à remplacer par la confirmation du joueur

    private readonly GameManager _gameManager;

    private EventBinding<PendingNextEvent> _pendingNextEventBinding;

    public ControllerSwapState(GameManager gameManager)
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
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
        _gameManager.GetUIManager().ShowControllerSwap();
    }

    public void OnPendingNextEvent(PendingNextEvent e)
    {
        _gameManager.ChangeState(new HuntingState(_gameManager, _gameManager.GetHuntingDuration()));
    }

    public void Tick(float deltaTime)
    {

    }

    public void Exit()
    {
        // TODO: Stoper l'affichage du panel
        EventBus<PendingNextEvent>.Deregister(_pendingNextEventBinding);
    }
}
