using Raylib_CsLo;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

public class Enemy()
{
    public Vector2 pos;
    public Vector2 size;
    public Rectangle Rect{
        get{ return new Rectangle(
            pos.Y,
            pos.X,
            size.Y,
            size.X);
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
class EnemyFormation
{
    public List<Enemy> enemies = new List<Enemy>();

    int rows = 2;
    int cols = 2;

    int placeX = 0;
    int placeY = 40;

    int spaceBetween = 40;
    int enemySize = 40;

    public void Formation()
    {
        placeY = 40;
        for (int row = 0; row < rows; row++)
        {
            placeX = 0;
            for (int col = 0; col < cols; col++)
            {
                Vector2 place = new Vector2(placeX, placeY);
                enemies.Add(new Enemy()
                {
                    pos = place,
                    size = new(enemySize, enemySize),
                    Rect = new Rectangle(placeX, placeY, enemySize, enemySize)
                });
                placeX += enemySize + spaceBetween;
            }
            placeY += spaceBetween + enemySize;
        }
    }
    bool LeftCollision()
    {
        var leftedge = enemies.Min(enemy => enemy.pos.X);
        bool collision = false;

        if (leftedge < 0) {
            placeX = 0;
            collision = true;
        }
        return collision;
    }
    bool RightCollision()
    {
        var rightedsge = enemies.Max(enemy => enemy.pos.X + enemy.size.X);
        bool collision = false;
        if (rightedsge > 1600) {
            placeX = 1600 - enemySize;
            collision = true;
        }
        return collision;
    }
    public void Move()
    {
        foreach (Enemy enemy in enemies)
        {
            if(!enemy.isEnemy) continue;
            enemy.pos.X += enemy.speed;
            if (RightCollision() && !enemy.hasFlippedRight) {
                enemy.speed *= -1;
                enemy.hasFlippedRight = true;
                enemy.hasFlippedLeft = false;
            }
            if (LeftCollision() && !enemy.hasFlippedLeft) {
                enemy.speed *= -1;
                enemy.hasFlippedRight = false;
                enemy.hasFlippedLeft = true;
            }
        }
    }
}

