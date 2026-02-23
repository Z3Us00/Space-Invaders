using Raylib_CsLo;
using System;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

public class Bullet
{
    public Vector2 pos;
    public Vector2 size;
    public Vector2 direction;
    public Rectangle rect{
        get { return new Rectangle(pos.Y, pos.X, size.Y, size.X); }   
    }
    public bool isBullet = true;
    public float speed;
    public void Move(int dir, int screenEdge)
    {
        if (!isBullet)
            return;
        pos.Y += speed * dir;
        if((dir > 0 && pos.Y >= screenEdge) || (dir < 0 && pos.Y <= screenEdge))
        {
            isBullet = false;
        }
    }
    public bool CheckCollision(Rectangle target)
    {
        if (Raylib.CheckCollisionRecs(rect, target)) 
        {
            isBullet = false;
            pos = new Vector2(0, 0);
            return true;
        }
        return false;
    }
    public void Reactivate(Vector2 startpos)
    {
        this.pos = startpos;
        this.isBullet = true;
    }
}

