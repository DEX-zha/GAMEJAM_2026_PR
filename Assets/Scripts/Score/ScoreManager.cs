using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int player1Score = 0;
    [SerializeField] private int player2Score = 0;
    [SerializeField] private int currentRound = 1;

    public int GetPlayer1Score()
    {
        return player1Score;
    }
    public int GetPlayer2Score()
    {
        return player2Score;
    }
    public int GetCurrentRound()
    {
        return currentRound;
    }
    public bool IsFinalRound()
    {
        return currentRound >= 2;
    }

    public string GetPlayer1Role()
    {
        return currentRound == 1 ? "Cacheur" : "Chasseur";
    }

    public string GetPlayer2Role()
    {
        return currentRound == 1 ? "Chasseur" : "Cacheur";
    }

    public int ComputeScore(int foundFruits, int totalFruits, float timeRemaining, float totalTime)
    {
        float fruitScore = totalFruits > 0 ? (float)foundFruits / totalFruits : 0f;
        float timeScore = totalTime > 0f ? Mathf.Clamp01(timeRemaining / totalTime) : 0f;
        float totalScore = (fruitScore * 0.7f + timeScore * 0.3f) * 100f;
        return Mathf.RoundToInt(totalScore);
    }

    public void AddHunterScore(int amount)
    {
        if (currentRound == 1)
            player2Score += amount;
        else
            player1Score += amount;
    }

    public void NextRound()
    {
        currentRound++;
    }

    public void ResetScore()
    {
        player1Score = 0;
        player2Score = 0;
        currentRound = 1;
    }
}
