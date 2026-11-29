using UnityEngine.InputSystem;

public class ScoreState : PendingState
{
    private readonly int _foundFruits;
    private readonly float _timeRemaining;

    public ScoreState(GameManager gameManager, int foundFruits, float timeRemaining) : base(gameManager)
    {
        _foundFruits = foundFruits;
        _timeRemaining = timeRemaining;
    }

    public override void Enter()
    {
        base.Enter();

        int roundScore = Score.ComputeScore(_foundFruits, _gameManager.GetTotalFruits(), _timeRemaining, _gameManager.GetHuntingDuration());
        Score.AddHunterScore(roundScore);

        UI.ShowScoreScreen();
        UI.GetScorePanel().SetScores(Score.GetPlayer1Score(), Score.GetPlayer2Score(), Score.IsFinalRound(), Score.GetPlayer1Role(), Score.GetPlayer2Role());
    }

    public override void Tick(float deltaTime)
    {
        bool backPressed = (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                        || (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame);
        if (Score.IsFinalRound() && backPressed)
            _gameManager.BackToMenu();
    }

    protected override void OnNext()
    {
        if (Score.IsFinalRound())
        {
            Score.ResetScore();
            _gameManager.ChangeState(new RoleSelectionState(_gameManager));
            return;
        }

        Score.NextRound();
        _gameManager.ChangeState(new HidingState(_gameManager, _gameManager.GetHidingDuration()));
    }
}
