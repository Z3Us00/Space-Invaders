using Raylib_CsLo;
using System.Numerics;

public class Enemy
{
    SpriteRenderer sr;
    public Enemy(Texture sprite, Vector2 position)
    {
        texture = sprite;
        pos = position;
        sr = new SpriteRenderer();
    }
    public void Draw()
    {
        sr.Draw(texture, pos);
    }
    Texture texture;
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

    public float speed = 4f;
    float fireRate = 10f;
    public void Shoot()
    {
        if (!isEnemy) { return; }
        if(!CanShoot()) { return; }

        Bullet bullet = GetOrCreateBullet();
        bullet.Reactivate(new(pos.X+18, pos.Y+28));
    }
    public bool CanShoot(){
        Utils.Timer(ref fireRate);
        if (fireRate <= 0)
        {
            fireRate = 5f;
            return true;
        }
        return false;
    }
    Bullet CreateBullet(){
        return new Bullet
        {
            pos = pos + new Vector2(18, 0),
            size = new(4, 12),
            speed = 10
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
