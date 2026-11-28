using UnityEngine;

public class AfterHidingState : MonoBehaviour, IState
{
    public void Enter()
    {
        // TODO: Despawn the hiding player.
        // TODO: Despawn the fruit basket.
    }

    public void Tick(float deltaTime) { }

    public void Exit() { }
}
