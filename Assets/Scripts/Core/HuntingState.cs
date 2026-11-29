using UnityEngine;

public class HuntingState : IState
{
    private readonly GameManager _gameManager;
    private readonly float _duration;
    private float _timeRemaining;
    private int _foundFruits;

    private EventBinding<ItemFoundEvent> _itemFoundBinding;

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
        _foundFruits = 0;

        if (_itemFoundBinding == null)
            _itemFoundBinding = new EventBinding<ItemFoundEvent>(OnItemFound);
        EventBus<ItemFoundEvent>.Register(_itemFoundBinding);

        _gameManager.GetPlayerManager().SwitchPlayerMode(false);
        _gameManager.GetPlayerManager().TeleportPlayer(_gameManager.GetHuntingSpawnPoint().position);
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(true);
        _gameManager.GetUIManager().ShowHuntingHUD();
    }

    public void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;

        _gameManager.GetUIManager().GetHuntingHUD().SetTimer(_timeRemaining, _duration);
        if (_timeRemaining <= 0f)
        {
            _gameManager.ChangeState(new ScoreState(_gameManager, _foundFruits, 0f));
        }
    }

    public void Exit()
    {
        EventBus<ItemFoundEvent>.Deregister(_itemFoundBinding);
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
    }

    private void OnItemFound(ItemFoundEvent e)
    {
        _foundFruits++;

        if (_foundFruits >= _gameManager.GetTotalFruits())
        {
            _gameManager.ChangeState(new ScoreState(_gameManager, _foundFruits, GetTimeRemaining()));
        }
    }
}
