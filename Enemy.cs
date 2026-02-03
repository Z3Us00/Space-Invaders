using Raylib_CsLo;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Numerics;

public class Enemy
{
    public Rectangle rectangle;
    public float speed = 3f;

    public Vector2 enemy_pos = new(800,40);
    public Vector2 enemy_size = new(40,40);

    public bool isEnemy = true;
    //true = right, fale = left
    private bool Direction = true;
    public void EnemeyMoveLoop()
    {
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
}

