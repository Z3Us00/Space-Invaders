using Raylib_CsLo;
using System;
using System.Numerics;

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