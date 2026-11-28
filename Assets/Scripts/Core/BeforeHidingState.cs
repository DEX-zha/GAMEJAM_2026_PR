using UnityEngine;

public class BeforeHidingState : MonoBehaviour, IState
{
    public void Enter()
    {
        // TODO: Show the start menu "Wait Player to start to hide".
    }

    public void Tick(float deltaTime) { }

    public void Exit() { }
}
