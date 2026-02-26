using Raylib_CsLo;
using System;

public class ScoreManager
{
    public static readonly ScoreManager Instance = new ScoreManager();

    int totalScore = 0;
    float multiplierDuration = 10f;
    float multiplier = 1.0f;
    public void DrawScore()
    {
        Raylib.DrawText(TotalScore().ToString(), 120, 830, 50, Raylib.WHITE);
        Raylib.DrawText(TotalMultiplier().ToString()+"x", 20, 820, 60, Raylib.YELLOW);
    }
    public void OnEnemyDie()
    {
        AddScore(100);
        GrowMultiplier(0.1f);
        multiplierDuration += 5f;
    }
    public void UpdateScoreManager()
    {
        Utils.Timer(ref multiplierDuration);
        if (multiplierDuration <= 0)
        {
            ResetMultiplier();
        }
    }
    public float ResetTotalScore()
    {
        totalScore = 0;
        return totalScore;
    }
    public float TotalScore() { return totalScore; }
    float ResetMultiplier()
    {
        multiplier = 1.0f;
        return multiplier;
    }
    public double TotalMultiplier()
    {
        return Math.Round(multiplier, 1);
    }
    void AddScore(float addScore)
    {
        totalScore += (int)(addScore * multiplier);
    }
    void GrowMultiplier(float amount)
    {
        multiplier += amount;
    }
}
