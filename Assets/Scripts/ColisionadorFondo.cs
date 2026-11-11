using UnityEngine;

public class ColisionadorFondo : MonoBehaviour
{
    private GameObject[] fondos;
    private GameObject[] pisos;
    private float ultimaXFondo;
    private float ultimaXPiso;

    void Awake()
    {

        fondos = GameObject.FindGameObjectsWithTag("fondo"); 
        pisos = GameObject.FindGameObjectsWithTag("piso"); 


        ultimaXFondo = fondos[0].transform.position.x; 
        ultimaXPiso = pisos[0].transform.position.x; 

        for (int i = 0; i < fondos.Length; i++)
        {
            if (ultimaXFondo < fondos[i].transform.position.x) 
            {
                ultimaXFondo = fondos[i].transform.position.x; 
            }
        }


        for (int i = 0; i < pisos.Length; i++)
        {
            if (ultimaXPiso < pisos[i].transform.position.x) 
            {
                ultimaXPiso = pisos[i].transform.position.x; 
            }
        }
    }


    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        if (objetoColisionado.gameObject.tag == "fondo")
        {
            Vector3 temp = objetoColisionado.transform.position;


            float ancho = objetoColisionado.GetComponent<BoxCollider2D>().bounds.size.x;

            temp.x = ultimaXFondo + ancho;
            objetoColisionado.transform.position = temp;
            ultimaXFondo = temp.x;
        }
        else if (objetoColisionado.gameObject.tag == "piso")
        {
            Vector3 temp = objetoColisionado.transform.position;


            float ancho = objetoColisionado.GetComponent<BoxCollider2D>().bounds.size.x;

            temp.x = ultimaXPiso + ancho;
            objetoColisionado.transform.position = temp;
            ultimaXPiso = temp.x;
        }
    }
}