using Raylib_CsLo;
using System;
using System.Numerics;
class Player
{	
	public float player_speed = 5f;
    public Rectangle player_rectangle;
	
    public Vector2 player_pos = new(780,800);
    public Vector2 player_size = new(40, 40);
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
    }
}
public class Bullet
{
    public float bullet_speed = -15f;
    public Rectangle bulletRectangle;

    public Vector2 bullet_pos;
    public Vector2 bullet_size = new(4, 12);

    //if bullet Trigger = true, moving, false behind player
    public bool bulletTrigger = false;

    public void BulletPos(Vector2 pos)
    {
        if (!bulletTrigger)
        {
            bullet_pos = pos;
        }
    }
    public void Shoot()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE))
        {
            bulletTrigger = true;
        }
        if (bulletTrigger)
        {
            bullet_pos.Y += bullet_speed;
            if (bullet_pos.Y < 0) //Place holder for, if bullet collides with enemy
            {
                bulletTrigger = false;
            }
        }
    }
}