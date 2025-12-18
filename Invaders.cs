using Raylib_CsLo;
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

    Player player = new();
    Bullet b = new();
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

        Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
        Raylib.DrawRectangleV(player.pos, player.size, Raylib.DARKBLUE);
        
        Raylib.EndDrawing();
    }
    private void Update()
    {
        player.KeyboardInputs();
        b.Shoot();
    }
}