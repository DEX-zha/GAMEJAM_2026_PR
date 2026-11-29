using UnityEngine;
using UnityEngine.InputSystem;

public abstract class GameState : IState
{
    protected readonly GameManager _gameManager;

    protected GameState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    protected PlayerManager Player => _gameManager.GetPlayerManager();
    protected UIManager UI => _gameManager.GetUIManager();
    protected ScoreManager Score => _gameManager.GetScoreManager();

    public virtual void Enter()
    {
    }

    public virtual void Tick(float deltaTime)
    {
    }

    public virtual void Exit()
    {
    }
}

public abstract class PendingState : GameState
{
    private EventBinding<PendingNextEvent> _binding;

    protected PendingState(GameManager gameManager) : base(gameManager)
    {
    }

    public override void Enter()
    {
        _binding ??= new EventBinding<PendingNextEvent>(_ => OnNext());
        EventBus<PendingNextEvent>.Register(_binding);
        Player.SetGameplayControlsEnabled(false);
    }

    public override void Exit()
    {
        EventBus<PendingNextEvent>.Deregister(_binding);
    }

    protected abstract void OnNext();
}

public abstract class TimedState : GameState
{
    private readonly float _duration;
    private float _timeRemaining;

    protected TimedState(GameManager gameManager, float duration) : base(gameManager)
    {
        _duration = duration;
    }

    public float GetTimeRemaining()
    {
        return Mathf.Max(0f, _timeRemaining);
    }

    public override void Enter()
    {
        _timeRemaining = _duration;
        Player.SetGameplayControlsEnabled(true);
    }

    public override void Tick(float deltaTime)
    {
        _timeRemaining -= deltaTime;
        ShowTimer(GetTimeRemaining(), _duration);

        Gamepad pad = Gamepad.current;
        bool skip = pad != null && Time.timeScale > 0f && (pad.leftShoulder.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame);
        if (_timeRemaining <= 0f || skip)
            _gameManager.ChangeState(Next());
    }

    public override void Exit()
    {
        Player.SetGameplayControlsEnabled(false);
    }

    protected abstract void ShowTimer(float remaining, float duration);

    protected abstract IState Next();
}
