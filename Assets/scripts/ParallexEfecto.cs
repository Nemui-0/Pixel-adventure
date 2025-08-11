using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public Transform cam;
    public float parallaxFactor;
    private float inicioX;
    private float spriteWidth;

    void Start()
    {
        inicioX = transform.position.x;
        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float temp = cam.position.x * (1 - parallaxFactor);
        float dist = cam.position.x * parallaxFactor;
        transform.position = new Vector3(inicioX + dist, transform.position.y, transform.position.z);

        if (temp > inicioX + spriteWidth)
        {
            inicioX += spriteWidth;
        }
        else if (temp < inicioX - spriteWidth)
        {
            inicioX -= spriteWidth;
        }
    }
}
