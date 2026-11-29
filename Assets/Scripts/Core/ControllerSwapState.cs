public class ControllerSwapState : PendingState
{
    public ControllerSwapState(GameManager gameManager) : base(gameManager)
    {
    }

    public override void Enter()
    {
        base.Enter();
        UI.ShowControllerSwap();
    }

    protected override void OnNext()
    {
        _gameManager.ChangeState(new HuntingState(_gameManager, _gameManager.GetHuntingDuration()));
    }
}
