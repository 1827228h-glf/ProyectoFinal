using UnityEngine;
using System.Collections;

public class ItemNitro : MonoBehaviour
{
    [Header("Ajustes del Turbo")]
    public float multiplicadorVelocidad = 2.0f; // Duplica la velocidad
    public float duracionTurbo = 3.0f;          // Dura 3 segundos
    public float velocidadRotacionItem = 100f;  // Para que el item gire y se vea bonito

    void Update()
    {
        // Esto hace que el item esté girando todo el tiempo en la calle
        transform.Rotate(Vector3.up * velocidadRotacionItem * Time.deltaTime);
    }

    // Se activa automáticamente cuando el carro atraviesa el item
    void OnTriggerEnter(Collider other)
    {
        // Comprobamos si lo que tocó el item fue el carro del jugador
        ControladorCarro carro = other.GetComponent<ControladorCarro>();

        if (carro != null)
        {
            // Iniciamos el efecto del turbo sin trabar el juego
            StartCoroutine(ActivarTurbo(carro));
        }
    }

    IEnumerator ActivarTurbo(ControladorCarro carro)
    {
        // 1. Escondemos el item visualmente y su collider para que no se agarre dos veces
        GetComponent<Collider>().enabled = false;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(false); 
        else GetComponent<MeshRenderer>().enabled = false;

        // 2. Guardamos la velocidad original y le damos el "subidón"
        float velocidadOriginal = carro.velocidadMax;
        carro.velocidadMax = velocidadOriginal * multiplicadorVelocidad;
        Debug.Log("¡NITRO ACTIVADO!");

        // 3. Esperamos los segundos de duración
        yield return new WaitForSeconds(duracionTurbo);

        // 4. Le devolvemos su velocidad normal al carro
        carro.velocidadMax = velocidadOriginal;
        Debug.Log("Fin del Nitro");

        // 5. Destruimos el objeto por completo de la escena
        Destroy(gameObject);
    }
}