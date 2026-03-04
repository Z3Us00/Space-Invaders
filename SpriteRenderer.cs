using System;
using System.Numerics;
using System.Transactions;
using Raylib_CsLo;
public class SpriteRenderer
{
    public SpriteRenderer() { }

    float rotation = 0;
    Color color = Raylib.WHITE;
    public void Draw(Texture sprite, Vector2 position, Vector2 size)
    {
        float scale = GetImageScale(sprite, size);

        Raylib.DrawTextureEx(sprite, position, rotation, scale, color);
    }
    float GetImageScale(Texture image, Vector2 size)
    {
        return size.X / image.width;
    }

}
