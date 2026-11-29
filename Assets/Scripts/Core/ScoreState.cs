public class ScoreState : IState
{
    private readonly GameManager _gameManager;

    public ScoreState(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Enter()
    {
        // TODO: Calculer le score de la manche (à voir si on compte le temps restant x le nombre d'objets trouvés / restants)
        _gameManager.GetUIManager().ShowScoreScreen();
        _gameManager.GetPlayerManager().SetGameplayControlsEnabled(false);
    }

    public void Tick(float deltaTime)
    {
        // TODO: Attendre le choix des joueurs (Rejouer / Quitter)
    }

    public void Exit()
    {
        // TODO: Réinitialiser la scène
        // TODO: Fermer l'écran de score
    }
}
