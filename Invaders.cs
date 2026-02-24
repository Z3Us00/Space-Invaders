using Raylib_CsLo;
using Raylib_CsLo.InternalHelpers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
public class Program
{
    public static void Main(string[] args)
    {
        Game SpaceInvaders = new Game();
        SpaceInvaders.Run();
    }
}
class Game
{
    const int screenWidth = 1600;
    const int screenHeight = 900;
    Player player = new()
    {
        speed = 5,
        pos = new(780, 800),
        size = new(40, 40)
    };
    Player shield = new()
    {
        speed = 5,
        pos = new(770, 775),
        size = new(60, 8)
    };
    EnemyFormation formation = new();
    public void Run()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetTargetFPS(60);
        formation.Formation();

        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }
        Raylib.CloseWindow();
    }
    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib.BLACK);
        //Score
        Raylib.DrawText(ScoreManager.Instance.TotalScore().ToString(), 1500, 830, 50,Raylib.WHITE);
        
        //Bullets
        foreach (Bullet b in player.playerBullets){
            if (!b.isBullet) { continue; }
            Raylib.DrawRectangleV(b.pos, b.size, Raylib.YELLOW);
        }
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (!b.isBullet) { continue; }
                Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
            }
        }

        //Rectangles
        Raylib.DrawRectangleV(shield.pos, shield.size, Raylib.BLUE);
        Raylib.DrawRectangleV(player.pos, player.size, Raylib.DARKBLUE);
        foreach (Enemy enemy in formation.enemies)
        {
            if (!enemy.isEnemy) { continue; }
            Raylib.DrawRectangleV(enemy.pos, enemy.size, Raylib.YELLOW);
        }

        Raylib.EndDrawing();
    }
    private void Update()
    {
        //Player
        UpdatePlayer();

        //Enemy
        UpdateEnemy();
        
        //Bullets
        MoveBullet();
        BulletCollision();
        //ScoreManager
        ScoreManager.Instance.UpdateScoreManager();

        formation.Move();        
        //If all enemies die game resets
        if (formation.enemies.All(enemy => !enemy.isEnemy)) { GameReset(); }
    }
    void UpdatePlayer()
    {
        player.KeyboardInputs();
        shield.KeyboardInputs();
        player.Shoot();
    }
    void UpdateEnemy()
    {
        foreach(Enemy enemy in formation.enemies)
        {
            enemy.Shoot();
        }
    }
    void MoveBullet()
    {
        //Move player bullets
        foreach (Bullet b in player.playerBullets){
            b.Move(-1, 0);
        }
        //Move enemy bullets
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                b.Move(1, screenHeight);
            }
        }
    }
    void BulletCollision()
    {
        //Check if playerBullets collide with enemies
        foreach (Bullet b in player.playerBullets){
            foreach (Enemy enemy in formation.enemies){
                if (!enemy.isEnemy) { continue; }

                if (b.CheckCollision(enemy.Rect)){
                    enemy.Die();
                    break;
                }
            }
        }
      
        //Check if enemyBullets collide with player
        foreach (Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                b.CheckCollision(player.rect);
                b.CheckCollision(shield.rect);
            }
        }
    }
    void GameReset()
    {
        player.pos = new(780, 800);
        shield.pos = new(770, 775);
        formation.enemies.Clear();
        formation.Formation();
        ScoreManager.Instance.ResetTotalScore();
        Console.WriteLine("Game reset!");
    }
}
    
public class Utils
{
    public static float Timer(ref float time)
    {
        if(time > 0)
        {
            time -= 0.1f;
        }
        return time;
    }
}

public class ScoreManager
{
    public static readonly ScoreManager Instance = new ScoreManager();
    
    int totalScore = 0;

    float multiplierDuration = 10f;
    float multiplier = 1.0f;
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
    public float TotalScore()
    { 
        return totalScore;
    }
    void AddScore(float addScore){
        totalScore += (int)(addScore * multiplier); 
    }
    void GrowMultiplier(float amount) {
        multiplier += amount;
    }
    float ResetMultiplier()
    {
        multiplier = 1.0f;
        return multiplier;
    }
    public float ResetTotalScore()
    {
        totalScore = 0;
        return totalScore;
    }
}