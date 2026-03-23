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
    /// <summary>
    /// Handles player inputs for movment and shooting.
    /// </summary>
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
    /// <summary>
    /// Reduces player hitpoints by dmgTaken
    /// </summary>
    /// <param name="dmgTaken">amount that is substracted from players hp</param>
    public void TakeDamage(int dmgTaken) {
        hp -= dmgTaken;
        if (hp <= 0){
            hp = 0;
            isActive = false;
        }
    }
    /// <summary>Tells if a bullet can be spawned. </summary>
    /// <remarks>
    /// This method is called in the Update() loop in Invaders.cs.
    /// Pending bullets are incremented in KeyboardInputs.
    /// </remarks>
    /// <returns>true if theres a pending bullet, otherwise false</returns>
    public bool CanShoot(){
        if(PendingBulletsList > 0) {
            PendingBulletsList = 0;
            return true;
        }
        return false;
    }
    /// <summary>
    /// Moves player back when player goes out of screen
    /// </summary>
    /// <param name="screenHeight">Used to hold the player on the screen vertically</param>
    /// <param name="screenWidth">Used to hold the player on the screen horizontally</param>
    public void OutOfBounds(int screenHeight, int screenWidth){
        //Up
        if (pos.Y < 0){
            pos.Y = 0;
        }
        //Down
        if (pos.Y > screenHeight - size.Y){
            pos.Y = screenHeight - size.Y;
        }
        //Left
        if (pos.X < 0){
            pos.X = 0;
        }
        //Right
        if (pos.X > screenWidth - size.X){
            pos.X = screenWidth - size.X;
        }
    }
}
