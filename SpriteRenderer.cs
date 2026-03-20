using System;
using System.Numerics;
using System.Transactions;
using Raylib_CsLo;
public class SpriteRenderer
{
    public SpriteRenderer() { }

    float rotation = 0;
    Color color = Raylib.WHITE;
    /// <summary>
    /// Draws texture, resized and positioned accordingly.
    /// </summary>
    /// <param name="sprite">The drawn texture.</param>
    /// <param name="position">Position of given texture.</param>
    /// <param name="size">Value which texture is resized to.</param>
    public void Draw(Texture sprite, Vector2 position, Vector2 size){
        float scale = GetImageScale(sprite, size);

        Raylib.DrawTextureEx(sprite, position, rotation, scale, color);
    }
    /// <summary>
    /// Calculates a value which is used to scale down the texture.
    /// </summary>
    /// <param name="image">Texture, used to get its width.</param>
    /// <param name="size">Width of the size.</param>
    /// <returns>float value used to scale the texture down by width.</returns>
    float GetImageScale(Texture image, Vector2 size){
        return size.X / image.width;
    }
}
