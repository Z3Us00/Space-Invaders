using Raylib_CsLo;
using System;

public class ScoreManager
{
    public static readonly ScoreManager Instance = new ScoreManager();

    int totalScore = 0;
    float multiplierDuration = 10f;
    float multiplier = 1.0f;
    /// <summary>
    /// Writes current total multiplier and total score.
    ///<param name="screenWidth">screen width for scaling text pos</param>
    ///<param name="screenWidth">screen hegiht for scaling text pos</param>
    /// </summary>
    public void DrawScore(float screenWidth, float screenHeigh){
        float ypos = screenHeigh * 0.9f;
        float xpos = screenWidth * 0.02f;
        Raylib.DrawText(TotalMultiplier().ToString() +"x:"+ TotalScore().ToString(), xpos, ypos, 60, Raylib.YELLOW);
    }
    /// <summary>
    /// Updates values used to calculate total score
    /// </summary>
    /// <remarks>Called on enemy kill</remarks>
    public void OnEnemyDie(){
        AddScore(100);
        GrowMultiplier(0.1f);
        multiplierDuration += 5f;
    }
    /// <summary>
    /// Resets multiplier when score multiplier runs out.
    /// </summary>
    public void UpdateScoreManager() {
        Utils.Timer(ref multiplierDuration);
        if (multiplierDuration <= 0) {
            ResetMultiplier();
        }
    }
    /// <summary>
    /// Resets total score.
    /// </summary>
    /// <returns>returns total score after its reset to 0</returns>
    public void ResetTotalScore(){
        totalScore = 0;
    }
    public float TotalScore() { return totalScore; }
    /// <summary>
    /// Resets score multiplier
    /// Called on GameReset
    /// </summary>
    public void ResetMultiplier(){
        multiplier = 1.0f;
    }
    /// <summary>
    /// Rounds the multiplier to be drawn on screen
    /// </summary>
    /// <returns>Rounded multiplier</returns>
    public double TotalMultiplier(){
        return Math.Round(multiplier, 1);
    }
    /// <summary>
    /// Adds multiplied score to total score.
    /// </summary>
    /// <param name="addScore">integer that is added to total score</param>
    void AddScore(float addScore)
    {
        totalScore += (int)(addScore * multiplier);
    }
    void GrowMultiplier(float amount)
    {
        multiplier += amount;
    }
}
