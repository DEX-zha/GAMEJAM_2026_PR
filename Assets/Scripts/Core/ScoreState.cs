using UnityEngine;
using UnityEngine.InputSystem;

public class ScoreState : IState
{
    private readonly GameManager _gameManager;
    private readonly int _foundFruits;
    private readonly float _timeRemaining;

    private EventBinding<PendingNextEvent> _pendingNextEventBinding;

    public ScoreState(GameManager gameManager) : this(gameManager, 0, 0f)
    {
    }

    public ScoreState(GameManager gameManager, int foundFruits, float timeRemaining)
    {
        _gameManager = gameManager;
        _foundFruits = foundFruits;
        _timeRemaining = timeRemaining;
    }

    public void Enter()
    {
        if (_pendingNextEventBinding == null)
            _pendingNextEventBinding = new EventBinding<PendingNextEvent>(OnPendingNextEvent);
        EventBus<PendingNextEvent>.Register(_pendingNextEventBinding);

        ScoreManager scoreManager = _gameManager.GetScoreManager();
        ScorePanelManager scorePanel = _gameManager.GetUIManager().GetScorePanel();

        int roundScore = scoreManager.ComputeScore(
            _foundFruits,
            _gameManager.GetTotalFruits(),
            _timeRemaining,
            _gameManager.GetHuntingDuration()
        );
        scoreManager.AddHunterScore(roundScore);

        _gameManager.GetUIManager().ShowScoreScreen();
        scorePanel.SetScores(
            scoreManager.GetPlayer1Score(),
            scoreManager.GetPlayer2Score(),
            scoreManager.IsFinalRound(),
            scoreManager.GetPlayer1Role(),
            scoreManager.GetPlayer2Role()
        );

        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
    }

    public void Tick(float deltaTime)
    {
        if (_gameManager.GetScoreManager().IsFinalRound() &&
            Gamepad.current != null &&
            Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            _gameManager.GetScoreManager().ResetScore();
            _gameManager.GetUIManager().ShowMainMenu();
        }
    }

    public void Exit()
    {
        EventBus<PendingNextEvent>.Deregister(_pendingNextEventBinding);
    }

    private void OnPendingNextEvent(PendingNextEvent e)
    {
        ScoreManager scoreManager = _gameManager.GetScoreManager();

        if (!scoreManager.IsFinalRound())
        {
            scoreManager.NextRound();
            _gameManager.ChangeState(new HidingState(_gameManager, _gameManager.GetHidingDuration()));
        }
        else
        {
            scoreManager.ResetScore();
            _gameManager.ChangeState(new RoleSelectionState(_gameManager));
        }
    }
}
