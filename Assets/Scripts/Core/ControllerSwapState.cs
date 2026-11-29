public class ControllerSwapState : IState
{
    private readonly GameManager _gameManager;

    public ControllerSwapState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        // TODO: Afficher le panel qui indique qu'il faut changer de manette
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre la confirmation du joueur pour passer à HuntingState
    }

    public void Exit()
    {
        // TODO: Stoper l'affichage du panel
    }
}
