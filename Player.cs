using Raylib_CsLo;
using System;
using System.Numerics;
class Player
{
    public Vector2 pos;
    public Vector2 size;
    public Rectangle rect {
        get { 
            return new Rectangle(pos.Y, pos.X, size.Y, size.X); 
        }
    }
    public List<Bullet> playerBullets = new List<Bullet>();
    public bool isActive = true;
    
    private int PendingBulletsList { get; set; }
    public int hp;

    public float speed = 5f;
    private float fireRate;
    public void KeyboardInputs()
    {
        if (!isActive) { return; }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W)){
            pos.Y -= speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S)){
            pos.Y += speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D)){
            pos.X += speed;}
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A)){
            pos.X -= speed;}
        
        Utils.Timer(ref fireRate);
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && fireRate <= 0){
            PendingBulletsList++;
            fireRate = 2f;
        }
    }
    public int TakeDamage(int dmgTaken) {
        hp -= dmgTaken;
        if (hp < 0)
        {
            hp = 0;
            isActive = false;
        }
        return hp;
    }
    public void Shoot()
    {
        if(!CanShoot()) { return; }
        foreach (float offset in GetBulletPositions())
        {
            Bullet bullet = GetOrCreateBullet(offset);
            bullet.Reactivate(new(pos.X + offset, pos.Y));
        }
    }
    bool CanShoot()
    {
        if(PendingBulletsList > 0) {
            PendingBulletsList = 0;
            return true;
        }
        return false;
    }
    Bullet CreateBullet(float offset){
        return new Bullet
        {
            pos = new(pos.X + offset, pos.Y), 
            size = new(6, 18),
            speed = 10,
        };
    }
    Bullet GetOrCreateBullet(float pos) {
        Bullet bullet = playerBullets.FirstOrDefault(bullet => !bullet.isBullet);
        if(bullet == null)
        {
            bullet = CreateBullet(pos);
            playerBullets.Add(bullet);
        }
        return bullet;
    }
    float[] GetBulletPositions()
    {
        int bulletamount = 1; // Max 3
        float[] offsets = { };

        //6 is bullet.size.x
        float center = (size.X - 6)/2;
        float left = (size.X - 6) / 3;
        float right = (size.X - 6) - left;
        if (bulletamount == 1) { return offsets = new float[] { center }; }
        else if (bulletamount == 2) { return offsets = new float[] { left, right}; }
        else if (bulletamount == 3) { return offsets = new float[] { left, center, right}; }
        else { Console.WriteLine("int bulletamount invalid amount in bullet.cs"); return offsets; }
    }
    public void OutOfBounds(int screenHeight, int screenWidth)
    {
        //Up
        if (pos.Y < 0)
        {
            pos.Y = 0;
        }
        //Down
        if (pos.Y > screenHeight - size.Y)
        {
            pos.Y = screenHeight - size.Y;
        }
        //Left
        if (pos.X < 0)
        {
            pos.X = 0;
        }
        //Right
        if (pos.X > screenWidth - size.X)
        {
            pos.X = screenWidth - size.X;
        }
    }
}
