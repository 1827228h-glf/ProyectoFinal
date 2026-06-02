using UnityEngine;

public class GirarLlantas : MonoBehaviour
{
    public float velocidadRotacion = 600.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Lee si estás presionando W o S (Avanzar/Retroceder)
        float movimientoInput = Input.GetAxis("Vertical");

        // Rota la llanta sobre su propio eje X (hacia adelante o atrás)
        transform.Rotate(Vector3.right * movimientoInput * velocidadRotacion * Time.deltaTime, Space.Self);
    }
}
