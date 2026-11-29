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
        // TODO: Afficher le bon panel avec UIManager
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
        // TODO: Cacher le panel
    }
}
