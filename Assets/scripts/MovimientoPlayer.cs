using UnityEngine;

public class MovimientoPlayer : MonoBehaviour
{
    public float velocidad = 5f;

    private Rigidbody2D rb;
    private Vector2 movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Captura el input horizontal (A/D o flechas)
        float movX = Input.GetAxisRaw("Horizontal");
        movimiento = new Vector2(movX, 0).normalized;
    }

    void FixedUpdate()
    {
        // Mueve al personaje
        rb.linearVelocity = new Vector2(movimiento.x * velocidad, rb.linearVelocity.y);
    }
}
