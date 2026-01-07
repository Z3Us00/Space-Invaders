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
    Bullet p_b = new();

    Enemy e = new();
    Bullet e_b = new();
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


        Raylib.DrawRectangleV(p_b.bullet_pos, p_b.bullet_size, Raylib.RED);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);

        Raylib.DrawRectangleV(e_b.bullet_pos, e_b.bullet_size, Raylib.ORANGE);
        Raylib.DrawRectangleV(e.enemy_pos, e.enemy_size, Raylib.YELLOW);

        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();

        p_b.Shoot();
        p_b.BulletPos(p.player_pos + new Vector2(18,0));
        
        e.EnemeyMoveLoop();
        e.CheckCollision(p_b);
        e.EnemeyShootLoop(e_b);
        
        e_b.BulletPos(e.enemy_pos + new Vector2(18,0));
    }
}