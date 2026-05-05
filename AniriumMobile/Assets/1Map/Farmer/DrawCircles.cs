using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawCircles : MonoBehaviour
{
    public GameObject BrushCircle;
    public bool Pressed;
    public bool CanPress;
    //public Texture2D tex;
    void Start()
    {
        //StartCoroutine(DrawCoroutine());
    }  
    public void FixedUpdate()
    {
        if (Input.GetMouseButton(0))
        {
            // Create a ray from the camera through the mouse position
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Debug.Log("GOO");
            // Perform the raycast and check if it hits an object
            if (Physics.Raycast(ray, out hit))
            {
                // Get the renderer and mesh collider from the hit object
                Renderer rend = hit.transform.GetComponent<MeshRenderer>();
                MeshCollider meshCollider = hit.collider as MeshCollider;
                Debug.Log("GOO1");
                // Ensure all necessary components and a texture exist
                if (rend != null && rend.sharedMaterial != null && rend.sharedMaterial.mainTexture != null && meshCollider != null)
                {
                    Texture2D tex = rend.material.mainTexture as Texture2D;
                    Debug.Log(tex);
                    // Get the UV coordinates of the hit point
                    Vector2 pixelUV = hit.textureCoord;
                    
                    // Convert the UV coordinates (0-1 range) to pixel coordinates
                    pixelUV.x *= 256;
                    pixelUV.y *= 256;
                    Debug.Log("GOO1212");
                    Debug.Log((int)pixelUV.x);
                    Color color = tex.GetPixel((int)pixelUV.x, (int)pixelUV.y);
                    color.a = 0f; // 0 is transparent
                    tex.SetPixel((int)pixelUV.x, (int)pixelUV.y, color);
                    tex.Apply(); // Apply changes
                }
            }
        }
    }
    /*public void FixedUpdate()
    {
        if ((Input.touchCount > 0 || Input.GetMouseButton(0)) && Pressed == false && CanPress == true)
        {
            Pressed = true;
            StartCoroutine(DrawCoroutine());
            
        }
        if(Input.touchCount == 0 && !Input.GetMouseButton(0))
        {
            Pressed = false;
            CanPress = true;
        }
        if(Pressed == true && CanPress == true)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            GameObject Spawned = Instantiate(BrushCircle, mousePos, Quaternion.identity);
        }
    }
    IEnumerator DrawCoroutine()
    {   
        yield return new WaitForSeconds(0.4f);
        Pressed = false;
        CanPress = false;
    }*/
}
