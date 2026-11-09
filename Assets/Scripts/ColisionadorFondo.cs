using UnityEngine;

public class ColisionadorFondo : MonoBehaviour
{
    private GameObject[] fondos;
    private GameObject[] pisos;
    private float ultimaXFondo;
    private float ultimaXPiso;

    void Awake()
    {
        // Encuentra todos los pedazos de fondo y piso por su etiqueta
        fondos = GameObject.FindGameObjectsWithTag("fondo"); 
        pisos = GameObject.FindGameObjectsWithTag("piso"); 

        // Toma la posición inicial en X del primer elemento
        ultimaXFondo = fondos[0].transform.position.x; 
        ultimaXPiso = pisos[0].transform.position.x; 

        // Barre todos los fondos para encontrar cuál es el que está más a la derecha
        for (int i = 0; i < fondos.Length; i++)
        {
            if (ultimaXFondo < fondos[i].transform.position.x) 
            {
                ultimaXFondo = fondos[i].transform.position.x; 
            }
        }

        // Hace lo mismo con los pisos
        for (int i = 0; i < pisos.Length; i++)
        {
            if (ultimaXPiso < pisos[i].transform.position.x) 
            {
                ultimaXPiso = pisos[i].transform.position.x; 
            }
        }
    }

    // Cuando la cámara (pared izquierda) toca un fondo o piso, lo mueve hacia adelante
    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        if (objetoColisionado.gameObject.tag == "fondo")
        {
            Vector3 temp = objetoColisionado.transform.position;

            // EL CAMBIO ESTÁ AQUÍ: Usamos bounds.size.x para leer el tamaño estirado real
            float ancho = objetoColisionado.GetComponent<BoxCollider2D>().bounds.size.x;

            temp.x = ultimaXFondo + ancho;
            objetoColisionado.transform.position = temp;
            ultimaXFondo = temp.x;
        }
        else if (objetoColisionado.gameObject.tag == "piso")
        {
            Vector3 temp = objetoColisionado.transform.position;

            // EL CAMBIO ESTÁ AQUÍ: Usamos bounds.size.x para leer el tamaño estirado real
            float ancho = objetoColisionado.GetComponent<BoxCollider2D>().bounds.size.x;

            temp.x = ultimaXPiso + ancho;
            objetoColisionado.transform.position = temp;
            ultimaXPiso = temp.x;
        }
    }
}