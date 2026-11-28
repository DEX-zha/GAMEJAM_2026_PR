using UnityEngine;

public class FindingState : MonoBehaviour, IState
{
    [SerializeField] private float _findingTimerMax = 300f;

    private float _findingTimerCurrent;
    private int _lastLoggedSecond = -1;
    private bool _hasTimedOut;

    public float TimeRemaining => Mathf.Max(0f, _findingTimerMax - _findingTimerCurrent);

    public void Enter()
    {
        _findingTimerCurrent = _findingTimerMax;
        _lastLoggedSecond = -1;
        _hasTimedOut = false;
        Debug.Log("Entering Finding State");

        // TODO: Spawn the finding player.
    }

    public void Tick(float deltaTime)
    {
        if (_hasTimedOut) return;

        _findingTimerCurrent -= deltaTime;

        int elapsedSeconds = Mathf.FloorToInt(_findingTimerCurrent);
        if (elapsedSeconds != _lastLoggedSecond)
        {
            _lastLoggedSecond = elapsedSeconds;
            Debug.Log($"Finding Timer: {elapsedSeconds}/{_findingTimerMax:0}s");
        }

        if (_findingTimerCurrent <= 0)
        {
            _hasTimedOut = true;
            // TODO: Transition to another state.
            Debug.Log("Finding time is over. Transitioning to another state.");
        }
    }

    public void Exit() { }
}
