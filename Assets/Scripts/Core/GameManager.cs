using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float hidingDuration = 300f;
    [SerializeField] private float huntingDuration = 300f;
    [SerializeField] private int totalFruits = 5;

    [SerializeField] private Transform _hidingSpawnPoint;
    [SerializeField] private Transform _huntingSpawnPoint;
    [SerializeField] private PlayerManager _playerManager;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private ScoreManager _scoreManager;

    private EntityStateMachine _stateMachine;

    public float GetHidingDuration()
    {
        return hidingDuration;
    }

    public float GetHuntingDuration()
    {
        return huntingDuration;
    }

    public int GetTotalFruits()
    {
        return totalFruits;
    }

    public Transform GetHidingSpawnPoint()
    {
        return _hidingSpawnPoint;
    }

    public Transform GetHuntingSpawnPoint()
    {
        return _huntingSpawnPoint;
    }

    public PlayerManager GetPlayerManager()
    {
        return _playerManager;
    }

    public UIManager GetUIManager()
    {
        return _uiManager;
    }

    public ScoreManager GetScoreManager()
    {
        return _scoreManager;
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
