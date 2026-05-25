using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    private GameManager gameManager; 

    [Header("Velocidades y Movimiento")]
    public float forwardSpeed = 10f; 
    public float lateralDodgeSpeed = 15f; 
    public float distanciaCarril = 4.5f; 

    [Header("Salto y Agacharse")]
    public float jumpForce = 12f; 
    public float tiempoAgachado = 1f; 
    public float extraGravedad = 30f; 

    private Rigidbody rb;
    private CapsuleCollider col;
    private int carrilActual = 1; 

    private bool isGrounded;
    private bool isDucking = false;

    private float colHeightNormal;
    private Vector3 colCenterNormal;
    private Vector3 escalaNormal;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();

        colHeightNormal = col.height;
        colCenterNormal = col.center;
        escalaNormal = transform.localScale;

        
        gameManager = Object.FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            carrilActual++;
            if (carrilActual > 2) carrilActual = 2; 
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            carrilActual--;
            if (carrilActual < 0) carrilActual = 0; 
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded) Saltar();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Agacharse();
        }
    }

    void FixedUpdate()
    {
        float targetX = 0f;
        if (carrilActual == 0) targetX = -distanciaCarril;
        else if (carrilActual == 2) targetX = distanciaCarril;

        Vector3 targetPosition = new Vector3(targetX, rb.position.y, rb.position.z + forwardSpeed * Time.fixedDeltaTime);
        Vector3 nuevaPosicion = Vector3.MoveTowards(rb.position, targetPosition, lateralDodgeSpeed * Time.fixedDeltaTime);
        
        rb.MovePosition(nuevaPosicion);

        if (!isGrounded)
        {
            rb.AddForce(Vector3.down * extraGravedad, ForceMode.Acceleration);
        }
    }

    private void Saltar()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        if (isDucking) Levantarse();
    }

    private void Agacharse()
    {
        if (!isDucking)
        {
            isDucking = true;

            if (!isGrounded)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -25f, rb.linearVelocity.z); 
            }

            col.height = colHeightNormal / 2f;
            col.center = new Vector3(colCenterNormal.x, colCenterNormal.y - 0.5f, colCenterNormal.z);
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y / 2f, escalaNormal.z);

            Invoke("Levantarse", tiempoAgachado);
        }
    }

    private void Levantarse()
    {
        CancelInvoke("Levantarse"); 
        isDucking = false;

        col.height = colHeightNormal;
        col.center = colCenterNormal;
        transform.localScale = escalaNormal;
    }

    void OnCollisionEnter(Collision choque)
    {
        
        Debug.Log("¡Acabo de chocar físicamente con: " + choque.gameObject.name + " | Su Tag es: " + choque.gameObject.tag);

        if (choque.gameObject.CompareTag("Obstaculo"))
        {
            if (gameManager != null)
            {
                Debug.Log("¡GameManager encontrado! Congelando el juego...");
                gameManager.MostrarGameOver();
            }
            else
            {
                Debug.LogError("¡ERROR! Choqué con el obstáculo, pero el GameManager es NULL.");
            }
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Moneda"))
        {
            Destroy(otro.gameObject);
        }
    }
}