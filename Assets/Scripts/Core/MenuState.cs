public class MenuState : GameState
{
    public MenuState(GameManager gameManager) : base(gameManager)
    {
    }

    public override void Enter()
    {
        Player.SetGameplayControlsEnabled(false);
        UI.ShowMainMenu();
    }
}
