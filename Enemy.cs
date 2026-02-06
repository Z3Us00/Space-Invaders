using Raylib_CsLo;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Numerics;

public class Enemy
{
    public Vector2 pos = new(800, 40);
    public Vector2 size = new(40, 40);
    public Rectangle rect { 
        get { return new Rectangle(
            pos.Y,
            pos.X, 
            size.Y, 
            size.X); } 
    }
    public bool isEnemy = true;
    private bool Direction = true;

    public float speed = 3f;
    float fireRate = 10f;

    public List<Enemy> enemies = new List<Enemy>();
    public void EnemyMoveLoop()
    {
        if(pos.X < 1510 && Direction)
        {
            pos.X += speed;
            if (pos.X > 1510)
            {
                Direction = false;
            }
        }            
        if (pos.X > 50 && !Direction)
        {
            pos.X -= speed;
            if (pos.X < 51)
            {
                Direction = true;
            }
        }
    }
    public bool CanShoot()
    {
        Utils.CoolDown(ref fireRate);
        if (fireRate <= 0)
        {
            fireRate = 5f;
            return true;
        }
        return false;
    }
    public Bullet CreateBullet()
    {
        return new Bullet
        {
            bullet_pos = pos + new Vector2(18, 0),
            bullet_size = new(4, 12),
            bullet_speed = 10
        };
    }
}

