public class HidingState : TimedState
{
    public HidingState(GameManager gameManager, float duration) : base(gameManager, duration)
    {
    }

    public override void Enter()
    {
        EventBus<RoundStartEvent>.Raise(new RoundStartEvent());
        Player.SwitchPlayerMode(true);
        base.Enter();
        Player.TeleportPlayer(_gameManager.GetHidingSpawnPoint().position);
        UI.ShowHidingHUD();
    }

    protected override void ShowTimer(float remaining, float duration)
    {
        UI.GetHidingHUD().SetTimer(remaining, duration);
    }

    protected override IState Next()
    {
        return new ControllerSwapState(_gameManager);
    }
}
