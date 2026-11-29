using UnityEngine;

public class ControllerSwapState : IState
{
    // TODO: Debug uniquement, à remplacer par la confirmation du joueur
    private const float DebugDuration = 5f;

    private readonly GameManager _gameManager;
    private float _timeRemaining;

    public ControllerSwapState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        _timeRemaining = DebugDuration;

        // TODO: Afficher le panel qui indique qu'il faut changer de manette
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre la confirmation du joueur pour passer à HuntingState
        _timeRemaining -= deltaTime;

        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new HuntingState(_gameManager, _gameManager.GetHuntingDuration()));
        }
    }

    public void Exit()
    {
        // TODO: Stoper l'affichage du panel
    }
}
