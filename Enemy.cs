using Raylib_CsLo;
using System.Numerics;
///
public class Enemy
{
    public Vector2 pos;
    public Vector2 size;
    public Rectangle rect{
        get{ 
            return new Rectangle(pos.Y, pos.X, size.Y, size.X);
        }
        set { Rectangle rect = value; }
    }
    public List<Bullet> enemyBullets = new List<Bullet>();

    public bool isActive = true; 
    public bool hasFlippedRight = false;
    public bool hasFlippedLeft = true;

    public int hp = 100;

    public float speed = 4f;
    float fireRate = 20f;
    /// <summary>
    /// Reduce enemy hitpoints by dmgTaken
    /// </summary>
    /// <param name="dmgTaken">amount that is reduced from enemy hitpoints</param>
    public void TakeDamage(int dmgTaken)
    {
        hp -= dmgTaken;
        if(hp < 0)
        {
            hp = 0;
            isActive = false;
        } 
    }
    /// <summary>
    /// Used to tell when enemy is able to shoot
    /// </summary>
    /// <returns>returns true if enemy is able to shoot, otherwise false</returns>
    public bool CanShoot(){
        Utils.Timer(ref fireRate);
        if (fireRate <= 0)
        {
            fireRate = 20;
            return true;
        }
        return false;
    }
}
