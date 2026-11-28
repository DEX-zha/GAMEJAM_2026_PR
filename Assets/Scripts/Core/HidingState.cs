using UnityEngine;

public class HidingState : MonoBehaviour, IState
{
    [SerializeField] private float _hidingTimerMax = 300f;

    private float _hidingTimerCurrent;
    private int _lastLoggedSecond = -1;
    private bool _hasTimedOut;

    public float TimeRemaining => Mathf.Max(0f, _hidingTimerMax - _hidingTimerCurrent);

    public void Enter()
    {
        _hidingTimerCurrent = _hidingTimerMax;
        _lastLoggedSecond = -1;
        _hasTimedOut = false;
        Debug.Log("Entering Hiding State");

        // TODO: Spawn the hiding player.
        // TODO: Spawn the fruit basket.
        // TODO: Set up the map.
    }

    public void Tick(float deltaTime)
    {
        if (_hasTimedOut) return;

        _hidingTimerCurrent -= deltaTime;

        // Log once per elapsed second instead of once per frame.
        int elapsedSeconds = Mathf.FloorToInt(_hidingTimerCurrent);
        if (elapsedSeconds != _lastLoggedSecond)
        {
            _lastLoggedSecond = elapsedSeconds;
            Debug.Log($"Hiding Timer: {elapsedSeconds}/{_hidingTimerMax:0}s");
        }

        if (_hidingTimerCurrent <= 0)
        {
            _hasTimedOut = true;
            // TODO: Transition to another state, e.g. FoundState/GameOverState via the state machine.
            Debug.Log("Hiding time is over. Transitioning to another state.");
        }
    }

    public void Exit() { }
}