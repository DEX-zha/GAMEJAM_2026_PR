using UnityEngine;

public class EntityStateMachine
{
    private IState _currentState;

    public IState CurrentState => _currentState;

    public void TransitionTo(IState newState)
    {
        if (newState == null)
        {
            Debug.LogWarning("[StateMachine] Ignored transition to a null state.");
            return;
        }

        string previousStateName = _currentState != null ? _currentState.GetType().Name : "None";
        Debug.Log($"[StateMachine] State changed: {previousStateName} -> {newState.GetType().Name}");

        _currentState?.Exit();
        _currentState = newState;
        _currentState.Enter();
    }

    public void Tick(float dt) => _currentState?.Tick(dt);
}
