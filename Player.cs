using Raylib_CsLo;
using System;
using System.Numerics;
class Player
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
    }
}
class Bullet
{
    public float speed = -15f;
    public Vector2 pos = new(800, 400);
    public Vector2 size = new(4, 12);
    public void Shoot()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE))
        {
            pos.Y += speed;
        }
    }
}