public class RoleSelectionState : PendingState
{
    public RoleSelectionState(GameManager gameManager) : base(gameManager)
    {
    }

    public override void Enter()
    {
        base.Enter();
        UI.ShowRoleSelection();
        Score.ResetScore();
    }

    protected override void OnNext()
    {
        _gameManager.ChangeState(new HidingState(_gameManager, _gameManager.GetHidingDuration()));
    }
}
