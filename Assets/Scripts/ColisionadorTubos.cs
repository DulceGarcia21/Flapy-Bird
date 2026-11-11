using UnityEngine;

public class ColisionadorTubos : MonoBehaviour
{
    private GameObject[] grupoTubos;
    public float distanciaX = 6.0f;
    public float posicionInicialX = 12.0f;
    public float yMin = -2.0f;
    public float yMax = 2.0f;

    void Awake()
    {
        grupoTubos = GameObject.FindGameObjectsWithTag("tubo grupo");

        for (int i = 0; i < grupoTubos.Length; i++)
        {
            Vector3 temp = grupoTubos[i].transform.position;
            temp.x = posicionInicialX + (i * distanciaX);
            temp.y = Random.Range(yMin, yMax);
            grupoTubos[i].transform.position = temp;
        }
    }

    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        if (objetoColisionado.gameObject.tag == "tubo grupo")
        {
            float maxX = grupoTubos[0].transform.position.x;
            for (int i = 1; i < grupoTubos.Length; i++)
            {
                if (grupoTubos[i].transform.position.x > maxX)
                {
                    maxX = grupoTubos[i].transform.position.x;
                }
            }

            Vector3 temp = objetoColisionado.transform.position;
            temp.x = maxX + distanciaX;
            temp.y = Random.Range(yMin, yMax);

            objetoColisionado.transform.position = temp;

            foreach (Transform hijo in objetoColisionado.transform)
            {
                if (hijo.gameObject.tag == "PoderInvulnerable" || hijo.gameObject.tag == "PoderPuntos")
                {
                    hijo.gameObject.SetActive(true);
                }
            }
        }
    }
}