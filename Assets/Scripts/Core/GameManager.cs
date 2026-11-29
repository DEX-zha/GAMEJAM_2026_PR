using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float hidingDuration = 300f;
    [SerializeField] private float huntingDuration = 300f;

    // TODO: Ajouter les références nécessaires aux states (PlayerManager, UIManager, spawn points, ...)

    private EntityStateMachine _stateMachine;

    public float GetHidingDuration()
    {
        return hidingDuration;
    }

    public float GetHuntingDuration()
    {
        return huntingDuration;
    }

    private void Awake()
    {
        _stateMachine = new EntityStateMachine();
    }

    private void Start()
    {
        // Flow : RoleSelectionState -> HidingState -> ControllerSwapState -> HuntingState -> ScoreState
        ChangeState(new RoleSelectionState(this));
    }

    private void Update()
    {
        _stateMachine.Tick(Time.deltaTime);
    }

    public void ChangeState(IState newState)
    {
        _stateMachine.TransitionTo(newState);
    }
}
