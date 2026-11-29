using UnityEngine;

public class HuntingState : IState
{
    private readonly GameManager _gameManager;
    private readonly float _duration;
    private float _timeRemaining;

    public float GetTimeRemaining()
    {
        return Mathf.Max(0f, _timeRemaining);
    }

    public HuntingState(GameManager gameManager, float duration)
    {
        _gameManager = gameManager;
        _duration = duration;
    }

    public void Enter()
    {
        _timeRemaining = _duration;

        _gameManager.GetPlayerManager().SwitchPlayerMode(false);
        _gameManager.GetPlayerManager().TeleportPlayer(_gameManager.GetHuntingSpawnPoint().position);
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(true);
        _gameManager.GetUIManager().ShowHuntingHUD();
    }

    public void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;

        // TODO: Si tous les fruits trouvés -> scoreState
        _gameManager.GetUIManager().GetHuntingHUD().SetTimer(_timeRemaining, _duration);
        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new ScoreState(_gameManager));
        }
    }

    public void Exit()
    {
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
    }
}
