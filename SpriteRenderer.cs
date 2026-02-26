using System;
using System.Numerics;
using System.Transactions;
using Raylib_CsLo;
public class SpriteRenderer
{
    public SpriteRenderer() { }
    Color color = Raylib.WHITE;
    public void Draw(Texture sprite, Vector2 position)
    {
        Raylib.DrawTextureV(sprite, position, color);
    }
}
