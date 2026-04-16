using UnityEngine;

public class LogicaJugador : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 7f;
    public bool puedeMoverse = true; 

    private Rigidbody2D rb;
    private Animator anim;
    private bool tocandoSuelo = true;

    void Start()
    {
        // Obtenemos las referencias a los componentes
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Si el jugador murió o no puede moverse, salimos del Update
        if (puedeMoverse == false) return;

        // 1. Lógica de Movimiento Horizontal
        float movimientoX = Input.GetAxis("Horizontal"); 
        rb.linearVelocity = new Vector2(movimientoX * velocidad, rb.linearVelocity.y);

        // 2. Avisar al Animator la velocidad (para Zorro_Correr)
        // Usamos Abs para que siempre sea positivo aunque vaya a la izquierda
        anim.SetFloat("Velocidad", Mathf.Abs(movimientoX));

        // 3. Voltear al personaje (Giro de Sprite)
        if (movimientoX > 0)
        {
            transform.localScale = new Vector3(1, 1, 1); // Mira a la derecha
        }
        else if (movimientoX < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1); // Mira a la izquierda
        }

        // 4. Lógica de Salto
        if (Input.GetButtonDown("Jump") && tocandoSuelo) 
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            tocandoSuelo = false;
            anim.SetBool("enSuelo", false); // Cambia a animación de salto
        }
    }

    // Detectar cuando el zorro toca el suelo para volver a caminar/respirar
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Si toca cualquier cosa que sea "Escenario" o suelo (puedes ajustar el Tag si usas uno)
        if (collision.gameObject.CompareTag("Escenario") || collision.contacts[0].normal.y > 0.5f)
        {
            tocandoSuelo = true;
            anim.SetBool("enSuelo", true); // Vuelve a Idle o Run
        }
    }

    // LÓGICA DE COLISIONES (PREMIOS Y ENEMIGOS)
    private void OnTriggerEnter2D(Collider2D colision)
    {
        // 1. Criterio 5 y 6: ¿Chocamos con un Premio?
        if (colision.gameObject.CompareTag("Premio"))
        {
            Debug.Log("¡Premio recolectado!");
            Destroy(colision.gameObject);
        }

        // 2. Criterio 6: ¿Chocamos con un Enemigo?
        if (colision.gameObject.CompareTag("Enemigo"))
        {
            Debug.Log("¡Chocaste con un Enemigo!");
            anim.SetTrigger("Golpe"); // Activa la animación Zorro_Hurt
            puedeMoverse = false; 
            rb.linearVelocity = Vector2.zero; // Detiene el movimiento de golpe
        }

        // 3. Criterio 6: ¿Caímos al vacío (peligro)?
        if (colision.gameObject.CompareTag("Muerte"))
        {
            Debug.Log("¡Te caíste al vacío! Fin del juego.");
            puedeMoverse = false;
        }
    }
}