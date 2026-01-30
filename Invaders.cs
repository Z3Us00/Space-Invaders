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
    const int screenWidth = 1600;
    const int screenHeight = 900;

    Player p = new()
    {
        player_speed = 5, 
        player_pos = new(780, 800),
        player_size = new(40, 40)
    };
    Player shield = new()
    {
        player_speed = 5,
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
        //Raylib.DrawRectangleV(e_b.bullet_pos, e_b.bullet_size, Raylib.ORANGE);
        foreach (Bullet b in bulletList)
        {
            Raylib.DrawRectangleV(b.bullet_pos, b.bullet_size, Raylib.YELLOW);
        }
        //Rectangles
        Raylib.DrawRectangleV(shield.player_pos, shield.player_size, Raylib.BLUE);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);
        //Raylib.DrawRectangleV(e.enemy_pos, e.enemy_size, Raylib.YELLOW);

        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();
        shield.KeyboardInputs();

        BulletUpdate();

        //e.EnemeyShootLoop(e_b);
        //Collisions
    }
    public void BulletUpdate()
    {
        

       if (p.PendingList > 0)
       {
            bulletList.Add(new Bullet { bullet_pos = p.player_pos + new Vector2(18, 0) });
            p.PendingList--;
       }


        List<Bullet> toDelete = new List<Bullet>();
        foreach (Bullet b in bulletList) {
            b.bullet_pos.Y += b.bullet_speed;

            if (b.bullet_pos.Y < 0) {
                toDelete.Add(b);
            }
        }
        foreach (Bullet b in toDelete) { bulletList.Remove(b); }
    }
}