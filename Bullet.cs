using Raylib_CsLo;
using System;
using System.Numerics;

public class Bullet
{
    public Vector2 bullet_pos;
    public Vector2 bullet_size;    
    public Rectangle rect{
        get { return new Rectangle(bullet_pos.Y, bullet_pos.X, bullet_size.Y, bullet_size.X); }   
    }
    public bool isBullet = true;
    public float bullet_speed;
    public void Move(int dir, int screenEdge)
    {
        bullet_pos.Y += bullet_speed * dir;
        if((dir > 0 && bullet_pos.Y >= screenEdge) || (dir < 0 && bullet_pos.Y <= screenEdge))
        {
            isBullet = false;
        }
    }
    public bool CheckCollision(Rectangle target)
    {
        if (Raylib.CheckCollisionRecs(rect, target)) {
            isBullet = false;
        }
        else { 
            isBullet = true; 
        }
        return isBullet;
    }
}
