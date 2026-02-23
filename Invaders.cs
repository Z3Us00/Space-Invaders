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
    List<Bullet> enemyBullets = new List<Bullet>();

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
    ScoreManager scoreManager = new();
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
        Raylib.DrawText(scoreManager.TotalScore().ToString(), 1500, 830, 50,Raylib.WHITE);
        //Bullets
        foreach (Bullet b in player.playerBullets){
            if (!b.isBullet) { continue; }
            Raylib.DrawRectangleV(b.pos, b.size, Raylib.YELLOW);
        }
        foreach (Bullet b in enemyBullets){
            if (!b.isBullet) { continue; }
            Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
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
        PlayerInputs();
        player.Shoot();

        HandleBullets();      
        formation.Move();
        EnemyShooting();
        

        //If all enemies die game resets
        if (formation.enemies.All(enemy => !enemy.isEnemy)) { GameReset(); }
    }
    void PlayerInputs()
    {
        player.KeyboardInputs();
        shield.KeyboardInputs();
    }
    void EnemyShooting()
    {
        foreach (Enemy enemy in formation.enemies){
            if(!enemy.CanShoot()) { return; }
            Bullet bullet = enemy.CreateBullet();
            bullet.Reactivate(new(enemy.pos.X+18, enemy.pos.Y+28));
        }
    }        
    void HandleBullets()
    {
        foreach (Bullet b in player.playerBullets)
        {
            b.Move(-1, 0);
            foreach(Enemy enemy in formation.enemies)
            {
                if (!enemy.isEnemy) { continue; }
                if (b.CheckCollision(enemy.Rect)){
                    enemy.Die(scoreManager);
                    break;
                }
            }
        }
        foreach (Bullet b in enemyBullets)
        {
            b.Move(1, screenHeight);
            b.CheckCollision(player.rect);
            b.CheckCollision(shield.rect);
        }
    }
    void GameReset()
    {
        player.pos = new(780, 800);
        shield.pos = new(770, 775);
        formation.enemies.Clear();
        formation.Formation();
        Console.WriteLine("Game reset!");
    }
}
    
public class Utils
{
    public static float CoolDown(ref float time)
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
    int totalScore = 0;
    int addScore = 100;
    float multiplier = 1.0f;
    public int TotalScore()
    {
        return totalScore;
    }
    public void AddScore()
    {
        
        totalScore += addScore; 
    }
    public float Multiplier() {
        multiplier += 0.1f;
        return multiplier;
    }
}