using System.Numerics;
using Raylib_CsLo;
class EnemyFormation
{
    public EnemyFormation() {
    }
    public List<Enemy> enemies = new List<Enemy>();

    int rows = 2;
    int cols = 2;

    int placeX = 0;
    int placeY = 40;

    int spaceBetween = 40;
    int enemySize = 80;

    public void Formation()
    {
        placeY = 40;
        for (int row = 0; row < rows; row++)
        {
            placeX = 0;
            for (int col = 0; col < cols; col++)
            {
                Vector2 place = new Vector2(placeX, placeY);
                Enemy e = new Enemy();
                e.pos = place;
                e.size = new Vector2(enemySize, enemySize);
                e.Rect = new Rectangle(placeX, placeY, enemySize, enemySize);
                enemies.Add(e);

                placeX += enemySize + spaceBetween;
            }
            placeY += spaceBetween + enemySize;
        }
    }
    bool LeftCollision()
    {
        var leftedge = enemies.Min(enemy => enemy.pos.X);
        bool collision = false;

        if (leftedge < 0)
        {
            placeX = 0;
            collision = true;
        }
        return collision;
    }
    bool RightCollision()
    {
        var rightedsge = enemies.Max(enemy => enemy.pos.X + enemy.size.X);
        bool collision = false;
        if (rightedsge > 1600)
        {
            placeX = 1600 - enemySize;
            collision = true;
        }
        return collision;
    }
    public void Move()
    {
        foreach (Enemy enemy in enemies)
        {
            if (!enemy.isEnemy) continue;
            enemy.pos.X += enemy.speed;
            enemy.pos.Y += 0.2f;
            if (RightCollision() && !enemy.hasFlippedRight)
            {
                enemy.speed *= -1;
                enemy.hasFlippedRight = true;
                enemy.hasFlippedLeft = false;
            }
            if (LeftCollision() && !enemy.hasFlippedLeft)
            {
                enemy.speed *= -1;
                enemy.hasFlippedRight = false;
                enemy.hasFlippedLeft = true;
            }
        }
    }
}

