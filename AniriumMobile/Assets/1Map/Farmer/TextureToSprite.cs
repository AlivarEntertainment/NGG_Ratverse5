using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureToSprite : MonoBehaviour
{
    // Assign a Texture2D in the Inspector if needed, or get it dynamically
    public RenderTexture renderTexture;
    public SpriteMask spriteMask;
   
    public SpriteRenderer spriteRenderer; // Assign the SpriteRenderer here

    void FixedUpdate()
    {
        if (renderTexture != null && spriteMask != null)
        {
            RenderTexture currentActiveRT = RenderTexture.active;

            // Set the target render texture as the active one
            RenderTexture.active = renderTexture;

            // Create a new Texture2D and read the pixels from the active RenderTexture
            Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, false);
            texture2D.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            texture2D.Apply(); // Apply the changes to the texture

            // Restore the previously active render texture
            RenderTexture.active = currentActiveRT;

            // Create a Sprite from the Texture2D and assign it to the SpriteRenderer/Image
            Sprite newSprite = Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));
            spriteRenderer.sprite = newSprite;
            spriteMask.sprite = newSprite;
        }
    }

}
