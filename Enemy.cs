using Raylib_CsLo;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Numerics;

public class Enemy
{
    public Rectangle enemyRectangle;
    public float speed = 3f;

    public Vector2 enemy_pos = new(800,40);
    public Vector2 enemy_size = new(40,40);

    public bool isEnemy = true;
    //true = right, fale = left
    public bool Direction = true;
    public void EnemeyMoveLoop()
    {
        
        if (!isEnemy) {return;}

        if(enemy_pos.X < 1510 && Direction)
        {
            enemy_pos.X += speed;
            if (enemy_pos.X > 1510)
            {
                Direction = false;
            }
        }            
        if (enemy_pos.X > 50 && !Direction)
        {
            enemy_pos.X -= speed;
            if (enemy_pos.X < 51)
            {
                Direction = true;
            }
        }
    }
    public void EnemyCollisions(Bullet b)
    {
        b.bulletRectangle = new(b.bullet_pos.X, b.bullet_pos.Y, b.bullet_size.X, b.bullet_size.Y);
        enemyRectangle = new(enemy_pos.X, enemy_pos.Y, enemy_size.X, enemy_size.Y);

        if (Raylib.CheckCollisionRecs(enemyRectangle,b.bulletRectangle))
        {
            b.bulletTrigger = false;
            isEnemy = false;
        }
    }
    public void EnemeyShootLoop(Bullet b)
    {
        if (!isEnemy) {return;}
        //bounds check
        if(b.bullet_pos.Y > 900) { b.bulletTrigger = false; }

        b.bulletTrigger = true;

        if(b.bullet_pos.Y < 900 && b.bulletTrigger) {
            b.bullet_pos.Y -= b.bullet_speed;
        }
        else { b.bulletTrigger = false; }
    }
}

