using UnityEngine;

public class ColisionadorTubos : MonoBehaviour
{
    private GameObject[] grupoTubos;
    public float distanciaX = 6.0f; // Ahora puedes controlar la separación desde el Inspector
    public float yMin = -2.0f;
    public float yMax = 2.0f;

    void Awake()
    {
        // Encuentra todos los grupos de tubos en la escena[cite: 1]
        grupoTubos = GameObject.FindGameObjectsWithTag("tubo grupo");

        // Asigna una altura aleatoria inicial a cada grupo al arrancar el juego[cite: 1]
        for (int i = 0; i < grupoTubos.Length; i++)
        {
            Vector3 temp = grupoTubos[i].transform.position;
            temp.y = Random.Range(yMin, yMax);
            grupoTubos[i].transform.position = temp;
        }
    }

    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        // Cuando el escáner de la cámara toca un grupo de tubos:
        if (objetoColisionado.gameObject.tag == "tubo grupo")
        {
            // 1. Buscamos en tiempo real cuál es el tubo que está MÁS A LA DERECHA de todos
            float maxX = grupoTubos[0].transform.position.x;
            for (int i = 1; i < grupoTubos.Length; i++)
            {
                if (grupoTubos[i].transform.position.x > maxX)
                {
                    maxX = grupoTubos[i].transform.position.x;
                }
            }

            // 2. Tomamos esa posición máxima y le sumamos la distanciaX para ubicar este tubo al final
            Vector3 temp = objetoColisionado.transform.position;
            temp.x = maxX + distanciaX;
            temp.y = Random.Range(yMin, yMax); // Le damos una nueva altura aleatoria segura[cite: 1]

            objetoColisionado.transform.position = temp;
        }
    }
}