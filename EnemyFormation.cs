using System.Numerics;
using Raylib_CsLo;
class EnemyFormation
{
    public EnemyFormation() {
    }
    public List<Enemy> enemies = new List<Enemy>();

    int rows = 2;
    int cols = 2;

    public float placeY;
    public float placeX;

    public float spaceBetween;
    public float enemySize;

    public float formationSpeed;
    /// <summary>
    /// Creates a formation of enemy objects
    /// Size is determined by variables:rows, cols.
    /// </summary>
    public void Formation() {
        placeY = 40;
        for (int row = 0; row < rows; row++){
            placeX = 1;
            for (int col = 0; col < cols; col++){
                Vector2 place = new Vector2(placeX, placeY);
                Enemy e = new Enemy();
                e.pos = place;
                e.size = new Vector2(enemySize, enemySize);
                e.rect = new Rectangle(placeX, placeY, enemySize, enemySize);
                enemies.Add(e);
                placeX += enemySize + spaceBetween;
            }
            placeY += enemySize + spaceBetween;
        }
    }
    /// <summary>
    /// Check if the most left enemy hits the left edge of the screen 
    /// Check if the most ríght enemy hits the right edge of the screen
    /// </summary>
    /// <param name="screenWidth">Screen width, used to check collision</param>
    /// <returns>true if either edge of the formation hits the screen edges, otherwise false</returns>
    bool FormationEdgeCollision(float screenWidth) {
        float leftEdge = enemies.Where(e => e.isActive).Min(e => e.pos.X);
        float rightEdge = enemies.Where(e => e.isActive).Max(e => e.pos.X+ e.size.X);

        if (leftEdge < 0) { return true; }
        else if (rightEdge > screenWidth) { return true; }
        return false;
    }
    /// <summary>
    ///Moves the enemy formation
    ///Changes direction when fomration hits the screen edges.
    ///<param name="screenWidth">screens right edge</param>
    /// </summary>
    public void Move(float screenWidth){
        if (FormationEdgeCollision(screenWidth)){
            formationSpeed *= -1;
        }
        foreach (Enemy enemy in enemies) {
            if (!enemy.isActive) { continue; }
            enemy.pos.X += formationSpeed;
            enemy.pos.Y += (screenWidth * 0.0001f);
        }
    }
}

