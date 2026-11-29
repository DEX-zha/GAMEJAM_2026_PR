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

        // TODO: Switch le joueur en Hunter
        _gameManager.GetPlayerManager().SwitchPlayerMode(false);
        _gameManager.GetPlayerManager().TeleportPlayer(_gameManager.GetHuntingSpawnPoint().position);
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(true);
        // TODO: Afficher le bon panel avec UIManager
        //_gameManager.GetUIManager().ShowInGameHUD();
    }

    public void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;

        // TODO: Timer
        // TODO: Si tous les fruits trouvés -> scoreState

        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new ScoreState(_gameManager));
        }
    }

    public void Exit()
    {
        // TODO: Désactiver les contrôles
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
        // TODO: Cacher le panel
    }
}
