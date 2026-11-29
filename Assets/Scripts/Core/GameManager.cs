using UnityEngine;
using UnityEngine.InputSystem;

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
    private bool _paused;

    public IState CurrentState => _stateMachine?.CurrentState;

    public float GetHidingDuration() => hidingDuration;
    public float GetHuntingDuration() => huntingDuration;
    public int GetTotalFruits() => totalFruits;
    public Transform GetHidingSpawnPoint() => _hidingSpawnPoint;
    public Transform GetHuntingSpawnPoint() => _huntingSpawnPoint;
    public PlayerManager GetPlayerManager() => _playerManager;
    public UIManager GetUIManager() => _uiManager;
    public ScoreManager GetScoreManager() => _scoreManager;

    private void Awake()
    {
        _stateMachine = new EntityStateMachine();
    }

    private void Start()
    {
        ChangeState(new MenuState(this));
    }

    private void Update()
    {
        _stateMachine.Tick(Time.deltaTime);

        bool pausePressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                         || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (pausePressed)
            TogglePause();
    }

    public void ChangeState(IState newState)
    {
        _stateMachine.TransitionTo(newState);
    }

    public void StartGame()
    {
        ChangeState(new RoleSelectionState(this));
    }

    public void BackToMenu()
    {
        _paused = false;
        Time.timeScale = 1f;
        ChangeState(new MenuState(this));
    }

    public void TogglePause()
    {
        if (CurrentState is not TimedState)
            return;

        _paused = !_paused;
        Time.timeScale = _paused ? 0f : 1f;
        _playerManager.SetGameplayControlsEnabled(!_paused);

        if (_paused)
            _uiManager.ShowPauseMenu();
        else if (CurrentState is HidingState)
            _uiManager.ShowHidingHUD();
        else
            _uiManager.ShowHuntingHUD();
    }
}
