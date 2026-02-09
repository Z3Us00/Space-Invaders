using Raylib_CsLo;
using Raylib_CsLo.InternalHelpers;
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
    List<Bullet> enemyBullets = new List<Bullet>();
    List<Bullet> playerBullets = new List<Bullet>();

    const int screenWidth = 1600;
    const int screenHeight = 900;

    Player player = new(){
        speed = 5, 
        pos = new(780, 800),
        size = new(40, 40)
    };
    Player shield = new(){
        speed = 5,
        pos = new(770, 775),
        size = new(60,8)
    };
    Enemy enemy = new();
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
        foreach (Bullet b in playerBullets)
        {
            Raylib.DrawRectangleV(b.pos, b.size, Raylib.YELLOW);
        }
        
        foreach (Bullet b in enemyBullets){
            Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
        }
        //Rectangles
        Raylib.DrawRectangleV(shield.pos, shield.size, Raylib.BLUE);    
        Raylib.DrawRectangleV(player.pos, player.size, Raylib.DARKBLUE);
        Raylib.DrawRectangleV(enemy.pos, enemy.size, Raylib.YELLOW);
        
        Raylib.EndDrawing();
    }
    private void Update()
    {
        player.KeyboardInputs();
        shield.KeyboardInputs();

        Bullet a = playerBullets.FirstOrDefault(bullet => !bullet.isBullet);
        Bullet c = enemyBullets.FirstOrDefault(bullet => !bullet.isBullet);
        if (player.CanShoot()){
            if (a == null)
            {
                a = player.CreateBullet();
                playerBullets.Add(a);
            }
            a.Reactivate(player.pos + new Vector2(18, 0));
        }

        if (enemy.CanShoot()) {
            if (c == null)
            {
                c = player.CreateBullet();
                enemyBullets.Add(c);
            }
            c.Reactivate(enemy.pos + new Vector2(18, enemy.size.X));
        }

        foreach (Bullet b in playerBullets) {
            b.Move(-1, 0);
            b.CheckCollision(enemy.rect);
        }

        foreach (Bullet b in enemyBullets) { 
            b.Move(1, screenHeight);
            b.CheckCollision(player.rect);
            b.CheckCollision(shield.rect);
        }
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