using Raylib_CsLo;
using System.Numerics;

public class Enemy
{
    public Vector2 pos;
    public Vector2 size;
    public Rectangle Rect{
        get{ 
            return new Rectangle(pos.Y, pos.X, size.Y, size.X);
        }
        set { Rectangle Rect = value; }
    }
    public List<Bullet> enemyBullets = new List<Bullet>();

    public bool isEnemy = true; 
    public bool hasFlippedRight = false;
    public bool hasFlippedLeft = true;

    public int hp = 100;

    public float speed = 4f;
    float fireRate = 20f;
    public int TakeDamage(int dmgTaken)
    {
        return hp -= dmgTaken;
    }
    public void Shoot()
    {
        if (!isEnemy) { return; }
        if(!CanShoot()) { return; }

        Bullet bullet = GetOrCreateBullet();
        bullet.Reactivate(new(pos.X+37, pos.Y+62));
    }
    public bool CanShoot(){
        Utils.Timer(ref fireRate);
        if (fireRate <= 0)
        {
            fireRate = 20;
            return true;
        }
        return false;
    }
    Bullet CreateBullet(){
        return new Bullet
        {
            pos = pos + new Vector2(37, 62),
            size = new(6, 18),
            speed = 8
        };
    }
    Bullet GetOrCreateBullet()
    {
        Bullet bullet = enemyBullets.FirstOrDefault(bullet => !bullet.isBullet);
        if (bullet == null)
        {
            bullet = CreateBullet();
            enemyBullets.Add(bullet);
        }
        return bullet;
    }
    public void Die()
    {
        ScoreManager.Instance.OnEnemyDie();
        isEnemy = false;
    }
}
