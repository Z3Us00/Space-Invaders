using Raylib_CsLo;
using System;
using System.Numerics;
public class Player
{	
	public float speed = 5f;
    public Rectangle player_rectangle;
	public Vector2 pos = new(780,800);
    public Vector2 size = new(40, 40);
    public void KeyboardInputs()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W))
        {
            pos.Y -= speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S))
        {
            pos.Y += speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D))
        {
            pos.X += speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A))
        {
            pos.X -= speed;
        }

        if (Raylib.IsKeyReleased(KeyboardKey.KEY_SPACE))
        {
            Bullet bullet = new();
            Raylib.DrawRectangleV(pos,new Vector2(3,8), Raylib.RED);
            bullet.pos.Y += speed;
        }
    }
}
public class Bullet
{
    public float speed = -10f;
    public Vector2 pos;
}
