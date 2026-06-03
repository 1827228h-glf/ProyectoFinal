using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControladorCarro : MonoBehaviour
{
    public float velocidadMax = 20f;
    public float velocidadGiro = 90f;

    private float movimientoInput;
    private float giroInput;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Congelamos por completo que el carro se vuelque o se vaya de lado por errores de física
        //rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        
        // Activamos la detección continua para que no atraviese el suelo
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        // Captura el teclado (W/S y A/D)
        movimientoInput = Input.GetAxis("Vertical");
        giroInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        // Calculamos cuánto debe avanzar hacia adelante en este fotograma
        Vector3 movimiento = transform.forward * movimientoInput * velocidadMax * Time.fixedDeltaTime;
        
        // Movemos la posición física del Rigidbody de forma segura
        rb.MovePosition(rb.position + movimiento);

        // Si el carro está avanzando o retrocediendo, permitimos el giro
        if (movimientoInput != 0)
        {
            float direccionGiro = movimientoInput > 0 ? 1f : -1f;
            float rotacion = giroInput * velocidadGiro * direccionGiro * Time.fixedDeltaTime;
            
            // Aplicamos la rotación en el eje Y de forma limpia
            Quaternion deltaRotation = Quaternion.Euler(Vector3.up * rotacion);
            rb.MoveRotation(rb.rotation * deltaRotation);
        }
    }
}