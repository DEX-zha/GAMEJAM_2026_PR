public class HuntingState : TimedState
{
    private int _foundFruits;
    private EventBinding<ItemFoundEvent> _itemFoundBinding;

    public HuntingState(GameManager gameManager, float duration) : base(gameManager, duration)
    {
    }

    public override void Enter()
    {
        _foundFruits = 0;
        _itemFoundBinding ??= new EventBinding<ItemFoundEvent>(OnItemFound);
        EventBus<ItemFoundEvent>.Register(_itemFoundBinding);

        Player.SwitchPlayerMode(false);
        base.Enter();
        Player.TeleportPlayer(_gameManager.GetHuntingSpawnPoint().position);
        UI.ShowHuntingHUD();
    }

    public override void Exit()
    {
        EventBus<ItemFoundEvent>.Deregister(_itemFoundBinding);
        base.Exit();
    }

    protected override void ShowTimer(float remaining, float duration)
    {
        UI.GetHuntingHUD().SetTimer(remaining, duration);
    }

    protected override IState Next()
    {
        return new ScoreState(_gameManager, _foundFruits, 0f);
    }

    private void OnItemFound(ItemFoundEvent e)
    {
        _foundFruits++;
        if (_foundFruits >= _gameManager.GetTotalFruits())
            _gameManager.ChangeState(new ScoreState(_gameManager, _foundFruits, GetTimeRemaining()));
    }
}
