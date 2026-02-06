using Raylib_CsLo;
using System;
using System.Numerics;
class Player
{
    public Vector2 pos = new(780, 800);
    public Vector2 size = new(40, 40);
    public Rectangle rect {
        get { 
            return new Rectangle(pos.Y, pos.X, size.Y, size.X); 
        }
    }
    public bool isActive = true;
    private int PendingList { get; set; }

    public float speed = 5f;
    private float fireRate;

    public void KeyboardInputs()
    {
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W)){
            pos.Y -= speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S)){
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

        Utils.CoolDown(ref fireRate);
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && fireRate <= 0)
        {
            PendingList++;
            fireRate = 5f;
        }
    }
    public bool CanShoot()
    {
        if(PendingList > 0) {
            PendingList = 0;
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
            bullet_speed = 15
        };
    }
}
