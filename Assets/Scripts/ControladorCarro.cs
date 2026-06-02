using UnityEngine;

public class ControladorCarro : MonoBehaviour
{
    public float velocidadMax = 20f;
    public float velocidadGiro = 90f;

    private float movimientoInput;
    private float giroInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Captura las teclas W/S (Avanzar) y A/D (Girar)
        movimientoInput = Input.GetAxis("Vertical");
        giroInput = Input.GetAxis("Horizontal");

        // 1. Mover hacia adelante o atrás
        transform.Translate(Vector3.forward * movimientoInput * velocidadMax * Time.deltaTime);

        // 2. Girar el carro sobre su propio eje Y solo si se está moviendo
        if (movimientoInput != 0)
        {
            float direccionGiro = movimientoInput > 0 ? 1f : -1f;
            transform.Rotate(Vector3.up, giroInput * velocidadGiro * direccionGiro * Time.deltaTime);
        }
    }
}
