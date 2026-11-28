using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private EntityStateMachine _stateMachine;
    void Start()
    {
        _stateMachine.TransitionTo(new HidingState());
    }

    void Awake()
    {
        _stateMachine = new EntityStateMachine();
    }

    // Update is called once per frame
    void Update()
    {
        _stateMachine.Tick(Time.deltaTime);
    }
}
