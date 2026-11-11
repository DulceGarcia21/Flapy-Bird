using System.Collections;
using UnityEngine;

public class GeneradorPoderes : MonoBehaviour
{
    [Header("Configuración de Poderes")]
    public GameObject[] prefabsPoderes; 
    public float tiempoAparicion = 10f; 
    public float distanciaFrenteAlJugador = 15f; 
    public float yMin = -2.0f; 
    public float yMax = 2.0f;  
    public float radioDeColision = 0.6f; 

    void Start()
    {
        StartCoroutine(RutinaGenerarPoderes());
    }

    IEnumerator RutinaGenerarPoderes()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoAparicion);

            if (Player.instancia != null && Player.instancia.esta_vivo)
            {
                GenerarPoderSeguro();
            }
        }
    }

    void GenerarPoderSeguro()
    {
        float posX = Player.instancia.transform.position.x + distanciaFrenteAlJugador;
        float posY = Random.Range(yMin, yMax);
        Vector2 posicionSpawneo = new Vector2(posX, posY);

        int intentos = 0;
        bool posicionSegura = false;


        while (intentos < 10 && !posicionSegura)
        {

            Collider2D obstaculo = Physics2D.OverlapCircle(posicionSpawneo, radioDeColision);


            if (obstaculo == null || (obstaculo.gameObject.tag != "tubo" && obstaculo.gameObject.tag != "piso"))
            {
                posicionSegura = true;
            }
            else
            {

                posX += 1.0f;
                posY = Random.Range(yMin, yMax);
                posicionSpawneo = new Vector2(posX, posY);
                intentos++;
            }
        }

        int indiceAleatorio = Random.Range(0, prefabsPoderes.Length);


        GameObject nuevoPoder = Instantiate(prefabsPoderes[indiceAleatorio], posicionSpawneo, Quaternion.identity);

        Destroy(nuevoPoder, 15f);
    }
}