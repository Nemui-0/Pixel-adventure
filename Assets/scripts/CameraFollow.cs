using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;

    public float suavizado = 0.125f;

    public Vector3 offset;

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + offset;

        posicionDeseada.y = transform.position.y;
        posicionDeseada.z = transform.position.z;

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
    }
}
