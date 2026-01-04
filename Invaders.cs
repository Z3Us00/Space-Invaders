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
    Bullet b = new();
    Enemey enemy = new();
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

        Raylib.DrawRectangleV(b.bullet_pos, b.bullet_size, Raylib.RED);
        Raylib.DrawRectangleV(p.player_pos, p.player_size, Raylib.DARKBLUE);
        Raylib.DrawRectangleV(enemy.pos, enemy.size, Raylib.YELLOW);
        
        Raylib.EndDrawing();
    }
    private void Update()
    {
        p.KeyboardInputs();

        b.Shoot();
        b.BulletPos(p.player_pos + new Vector2(18,0));
        enemy.EnemeyMoveLoop();
    }
}