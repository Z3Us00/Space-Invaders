using Raylib_CsLo;
using System;
using System.Drawing;
using System.Numerics;

public class Enemey
{
	public float speed = 3f;
    public Vector2 pos = new(800,40);
    public Vector2 size = new(40,40);
    public bool isEnemey = true;
    public bool Direction = true; //true = right, fale = left
    public void EnemeyMoveLoop()
    {

        while (isEnemey)
        {
            if(pos.X < 1510 && Direction)
            {
                pos.X += speed;
                if (pos.X > 1510)
                {
                    Direction = false;
                    Console.WriteLine(Direction);
                }
            }
            
            if (pos.X > 50 && !Direction)
            {
                pos.X -= speed;
                if (pos.X < 50)
                {
                    Direction = true;
                }
            }
        }
    }
}

