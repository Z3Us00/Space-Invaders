using Raylib_CsLo;
using System.Numerics;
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

    Player p = new();
    Player shield = new();
    Bullet p_b = new();

    Enemy e = new();
    Bullet e_b = new();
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
        }
        Raylib.CloseWindow();
    }
    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib.BLACK);

        //Bullets
        Raylib.DrawRectangleV(p_b.bullet_pos, p_b.bullet_size, Raylib.RED);
        Raylib.DrawRectangleV(e_b.bullet_pos, e_b.bullet_size, Raylib.ORANGE);

        //Rectangles
        Raylib.DrawRectangleV(shield.player_pos, shield.player_size, Raylib.BLUE);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);
        Raylib.DrawRectangleV(e.enemy_pos, e.enemy_size, Raylib.YELLOW);

        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();
        shield.KeyboardInputs();

        e_b.BulletPos(e.enemy_pos + new Vector2(18, 0));

        p_b.Shoot();
        p_b.BulletPos(p.player_pos + new Vector2(18,0));
        
        e.EnemeyMoveLoop();
        e.EnemeyShootLoop(e_b);
        //Collisions
        BulletCollisions();
    }
    public void BulletCollisions()
    {
        p_b.rectangle = new(p_b.bullet_pos.X, p_b.bullet_pos.Y, p_b.bullet_size.X, p_b.bullet_size.Y);
        e_b.rectangle = new(e_b.bullet_pos.X, e_b.bullet_pos.Y, e_b.bullet_size.X, e_b.bullet_size.Y);

        e.rectangle = new(e.enemy_pos.X, e.enemy_pos.Y, e.enemy_size.X, e.enemy_size.Y);
        p.rectangle = new(p.player_pos.X, p.player_pos.Y, p.player_size.X, p.player_size.Y);

        if (Raylib.CheckCollisionRecs(e.rectangle, p_b.rectangle))
        {
            p_b.bulletTrigger = false;
            e.isEnemy = false;
        }
        else if (Raylib.CheckCollisionRecs(p.rectangle, e_b.rectangle))
        {
            e_b.bulletTrigger = false;
        }
    }
}