using Raylib_CsLo;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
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

    Player p = new();
    Player shield = new();

    Enemy e = new();
    //sBullet e_b = new();
    public void Run()
    {
        p.PlayerParams(5,  new(780, 800), new(40, 40));
        shield.PlayerParams(5, new(770, 775), new(60,8));

        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
            Bullets();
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
        //Raylib.DrawRectangleV(shield.player_pos, shield.player_size, Raylib.BLUE);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);
        //Raylib.DrawRectangleV(e.enemy_pos, e.enemy_size, Raylib.YELLOW);

        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();

        BulletUpdate();
        //shield.KeyboardInputs();
        //e.EnemeyShootLoop(e_b);
        //Collisions
    }
    public void Bullets()
    {
        if(p.PendingList < 1) { return; }
        Console.WriteLine(bulletList.Count);
        for (int i = 0; i < p.PendingList; i++) {
            bulletList.Add(new Bullet());
            bulletList[i].BulletPos(p.player_pos);
        }
        p.PendingList = 0;
    }
    public void BulletUpdate()
    {
        List<Bullet> toDeleteBullets = new List<Bullet>();
        foreach (Bullet b in bulletList) {
            b.bullet_pos.Y += b.bullet_speed;
            if (b.bullet_pos.Y < 0) {
                toDeleteBullets.Add(b);
            }
        }
        foreach (Bullet b in toDeleteBullets) { bulletList.Remove(b); }
    }
}