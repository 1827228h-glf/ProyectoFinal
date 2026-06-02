using UnityEngine;

public class GeneradorNitros : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject prefabNitro; // Aquí arrastraremos la batería azul
    public Transform jugador;      // Aquí tu carro amarillo

    [Header("Ajustes")]
    public float tiempoEntreSpawns = 3f;  
    public float distanciaAdelante = 30f; 
    public float anchoDeCalle = 4f;       

    void Start()
    {
        InvokeRepeating("SpawnearNitro", 2f, tiempoEntreSpawns);
    }

    void SpawnearNitro()
    {
        if (jugador == null) return;

        float carrilAleatorio = Random.Range(-anchoDeCalle, anchoDeCalle);
        float posicionZAdelante = jugador.position.z + distanciaAdelante;

        Vector3 posicionSpawn = new Vector3(carrilAleatorio, 0.8f, posicionZAdelante);
        Instantiate(prefabNitro, posicionSpawn, Quaternion.identity);
    }
}