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

        _gameManager.GetPlayerManager().SwitchPlayerMode(true);
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(true);
        _gameManager.GetPlayerManager().TeleportPlayer(_gameManager.GetHidingSpawnPoint().position);
        _gameManager.GetUIManager().ShowHidingHUD();
    }

    public void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;

        // TODO: Si tous les fruits placés -> ControllerSwapState
        _gameManager.GetUIManager().GetHidingHUD().SetTimer(_timeRemaining, _duration);
        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new ControllerSwapState(_gameManager));
        }
    }

    public void Exit()
    {
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);

    }
}
