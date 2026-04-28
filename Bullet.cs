using Raylib_CsLo;
using System.Numerics;
/// <summary>
/// Represents a 
/// </summary>
public class Bullet
{
    public Vector2 pos;
    public Vector2 size;
    public Rectangle rect{
        get { return new Rectangle(pos.Y, pos.X, size.Y, size.X); }   
    }
    public bool isActive = true;
    public float speed;
    /// <summary>
    /// Move a bullet vertically and disable it offscreen
    /// </summary>
    /// <param name="dir">direction which bullets is moved vertically</param>
    /// <param name="screenHeight">used for offscreen calculations</param>
    public void Move(int dir, int screenHeight){
        if (!isActive) { return; }

        pos.Y += speed * dir;
        if((dir > 0 && pos.Y >= screenHeight) || (dir < 0 && pos.Y <= screenHeight))
            isActive = false;
    }
    /// <summary>
    /// Checks collision between bullet and specified target,
    /// Disables bullets on collision.
    /// </summary>
    /// <param name="target">Rectangle which bullet is checked to collide with</param>
    /// <returns>true if collision happened, otherwise false</returns>
    public bool CheckCollision(Rectangle target)
    {
        if (Raylib.CheckCollisionRecs(rect, target)) 
        {
            isActive = false;
            pos = new Vector2(0, 0);
            return true;
        }
        return false;
    }
    /// <summary>
    /// Respawns bullets on specified position
    /// </summary>
    /// <param name="startpos">bullets spawnpoint on reactivation</param>
    public void Reactivate(Vector2 startpos)
    {
        this.pos = startpos;
        this.isActive = true;
    }
    public static float GetBulletWidth(float screenWidth)
    {
        return screenWidth * 0.00375f;
    }
}

