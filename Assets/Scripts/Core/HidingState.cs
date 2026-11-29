using UnityEngine;

public class HidingState : IState
{
    private GameManager _gameManager;
    private float _duration;
    private float _timeRemaining;

    public float GetTimeRemaining()
    {
        return Mathf.Max(0f, _timeRemaining);
    }

    public HidingState(GameManager gameManager, float duration)
    {
        _gameManager = gameManager;
        _duration = duration;
    }

    public void Enter()
    {
        _timeRemaining = _duration;

        // TODO: Switch le joueur en Hider + activer les controles
        // TODO: Tp le joueur + activer les controles
        // TODO: Afficher le bon panel avec UIManager
    }

    public void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;

        // TODO: Timer
        // TODO: Si tous les fruits placés -> ControllerSwapState

        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new ControllerSwapState(_gameManager));
        }
    }

    public void Exit()
    {
        // TODO: Désactiver les contrôles
        // TODO: Cacher le panel
    }
}
