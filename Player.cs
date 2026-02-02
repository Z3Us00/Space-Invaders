using Raylib_CsLo;
using System;
using System.Numerics;
class Player
{	
	public float speed = 5f;
    public Rectangle rectangle;
    public int PendingList { get; set; }

    public Vector2 player_pos = new(780,800);
    public Vector2 player_size = new(40, 40);

    private float timeAmount;
    public void KeyboardInputs()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W)){
            player_pos.Y -= speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S)){
            player_pos.Y += speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D))
        {
            player_pos.X += speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A))
        {
            player_pos.X -= speed;
        }

        Utils.CoolDown(ref timeAmount);

        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && timeAmount <= 0)
        {
            PendingList++;
            timeAmount = 5f;
        }
    }
}
