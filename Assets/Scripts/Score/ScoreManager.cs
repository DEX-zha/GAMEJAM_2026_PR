using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int Score = 0;

    public int GetScore()
    {
        return Score;
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }

    public void SubtractScore(int amount)
    {
        Score -= amount;
    }

    public void ResetScore()
    {
        Score = 0;
    }
}