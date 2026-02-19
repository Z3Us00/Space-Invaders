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
            pos.Y -= speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S)){
            pos.Y += speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D)){
            pos.X += speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A)){
            pos.X -= speed;}

        Utils.CoolDown(ref fireRate);
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && fireRate <= 0){
            PendingList++;
            fireRate = 2f;}
    }
    public bool CanShoot()
    {
        if(PendingList > 0) {
            PendingList = 0;
            return true;
        }
        return false;
    }
    public Bullet CreateBullet(float bulletpos)
    {
        return new Bullet
        {
            pos = new(pos.X + bulletpos,pos.Y), 
            size = new(4, 12),
            speed = 10,
        };
    }
    public float[] BulletOffsets()
    {
        int bulletamount = 1; // Max 3
        float[] offsets = { };
 
        if (bulletamount == 1)
        {
            return offsets = new float[] { 18 };
        }
        else if (bulletamount == 2)
        {
            return offsets = new float[] { 12, 24 };
        }
        else if (bulletamount == 2)
        {
            return offsets = new float[] { 12, 18, 24 };
        }
        else { Console.WriteLine("int bulletamount invalid amount in bullet.cs"); return offsets; }
    }
}
