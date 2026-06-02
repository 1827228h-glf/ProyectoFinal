using UnityEngine;

public class SigueCarro : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform objetivo; // Aquí arrastraremos tu coche amarillo

    [Header("Ajustes de Distancia")]
    public float distancia = 6.0f;    // Qué tan atrás de la cajuela se para la cámara
    public float altura = 3.0f;       // Qué tan alta se posiciona respecto al suelo
    public float suavizado = 5.0f;    // Qué tan suave persigue al coche

    void LateUpdate()
    {
        if (objetivo == null) return;

        // Calcula la posición exacta a la que debe ir la cámara detrás del carro
        Vector3 posicionDeseada = objetivo.position - (objetivo.forward * distancia) + (Vector3.up * altura);
        
        // Mueve la cámara de forma fluida hacia esa posición
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);

        // Hace que la cámara siempre apunte su "mirada" hacia el coche
        transform.LookAt(objetivo.position + (Vector3.up * 1.5f));
    }
}