using TMPro;
using UnityEngine;

public class ScorePanelManager : MonoBehaviour
{
    [SerializeField] private TMP_Text winnerText;

    [SerializeField] private TMP_Text player1RoleText;
    [SerializeField] private TMP_Text player1ScoreText;
    [SerializeField] private GameObject player1Crown;

    [SerializeField] private TMP_Text player2RoleText;
    [SerializeField] private TMP_Text player2ScoreText;
    [SerializeField] private GameObject player2Crown;

    [SerializeField] private GameObject nextSection;
    [SerializeField] private GameObject endSection;

    public int computeScore(int foundedFruits, int totalFruits, float timeRemaining, float totalTime)
    {
        float fruitScore = totalFruits > 0 ? (float)foundedFruits / totalFruits : 0f;
        float timeScore = totalTime > 0f ? Mathf.Clamp01(timeRemaining / totalTime) : 0f;

        float totalScore = (fruitScore * 0.7f + timeScore * 0.3f) * 100f;
        return Mathf.RoundToInt(totalScore);
    }

    public void SetScores(int player1Score, int player2Score, bool isFinalRound = false, string player1Role = "Cacheur", string player2Role = "Chasseur")
    {
        player1RoleText.text = player1Role;
        player2RoleText.text = player2Role;

        player1ScoreText.text = $"{player1Score} PTS";
        player2ScoreText.text = $"{player2Score} PTS";

        bool p1Wins = player1Score > player2Score;
        bool p2Wins = player2Score > player1Score;

        player1Crown.SetActive(p1Wins);
        player2Crown.SetActive(p2Wins);

        if (p1Wins) winnerText.text = "VICTOIRE JOUEUR 1 !";
        else if (p2Wins) winnerText.text = "VICTOIRE JOUEUR 2 !";
        else winnerText.text = "EGALITE !";

        nextSection.SetActive(!isFinalRound);
        endSection.SetActive(isFinalRound);
    }
}
