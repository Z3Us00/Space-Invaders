using Raylib_CsLo;
using System;
using System.Numerics;
class Player
{	
	public float player_speed = 5f;
    public Rectangle rectangle;
    public int PendingList { get; set; }

    public Vector2 player_pos = new(780,800);
    public Vector2 player_size = new(40, 40);

    float fireRate = 0f;

    public void PlayerParams(float speed, Vector2 pos, Vector2 size)
    {
        player_speed = speed;
        player_pos = pos;
        player_size = size;
    }
    public void KeyboardInputs()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W)){
            player_pos.Y -= player_speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S)){
            player_pos.Y += player_speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D))
        {
            player_pos.X += player_speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A))
        {
            player_pos.X -= player_speed;
        }

        if (fireRate > 0)
        {
            fireRate -= 0.1f;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && fireRate <= 0)
        {
            PendingList++;
            fireRate = 3f;
        }
    }
}
