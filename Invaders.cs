using Raylib_CsLo;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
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
    List<Bullet> bulletList = new List<Bullet>();
    List<Bullet> toDelete = new List<Bullet>();

    const int screenWidth = 1600;
    const int screenHeight = 900;

    Player p = new()
    {
        speed = 5, 
        player_pos = new(780, 800),
        player_size = new(40, 40)
    };
    Player shield = new()
    {
        speed = 5,
        player_pos = new(770, 775),
        player_size = new(60,8)
    };

    Enemy e = new();
    //sBullet e_b = new();
    public void Run()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetTargetFPS(60);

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

        //Bullets
        foreach (Bullet b in bulletList)
        {
            Raylib.DrawRectangleV(b.bullet_pos, b.bullet_size, Raylib.YELLOW);
        }
        //Rectangles
        Raylib.DrawRectangleV(shield.player_pos, shield.player_size, Raylib.BLUE);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);

        if (e.isEnemy) {
            Raylib.DrawRectangleV(e.enemy_pos, e.enemy_size, Raylib.YELLOW);
        }
        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();
        shield.KeyboardInputs();

        BulletUpdate();
        BulletCollisions();

        e.EnemeyMoveLoop();
    }
    public void BulletCollisions()
    {
        e.rectangle = new(e.enemy_pos.X, e.enemy_pos.Y,e.enemy_size.X,e.enemy_size.Y);
        foreach (Bullet b in bulletList)
        {
            b.rectangle = new(b.bullet_pos.X, b.bullet_pos.Y, b.bullet_size.X, b.bullet_pos.X);
            bool overlap = Raylib.CheckCollisionRecs(b.rectangle, e.rectangle);
            if (overlap)
            {
                toDelete.Add(b);
                e.isEnemy = false;
            }
        }
    }
    public void BulletUpdate()
    {
        if (p.PendingList > 0)
        {
            bulletList.Add(new Bullet { bullet_pos = p.player_pos + new Vector2(18, 0) });
            p.PendingList--;
        }
        foreach (Bullet b in bulletList) {
            b.bullet_pos.Y += b.bullet_speed;

            if (b.bullet_pos.Y < 0) {
                toDelete.Add(b);
            }
        }
        foreach (Bullet b in toDelete) { bulletList.Remove(b); }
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