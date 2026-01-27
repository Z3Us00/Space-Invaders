using Raylib_CsLo;
using System;
using System.Numerics;

public class Bullet
{
    public float bullet_speed = -15f;
    public Rectangle rectangle;

    public Vector2 bullet_pos;
    public Vector2 bullet_size = new(4, 12);

    public void BulletPos(Vector2 pos)
    {
         bullet_pos = pos;    
    }
}