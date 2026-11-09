using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player instancia;

    [SerializeField] private float velocidad = 3.0f;
    [SerializeField] private float fuerza_rebote = 5.0f;
    [SerializeField] private float divisorRotacion = 21f;

    private Rigidbody2D rb;
    private Animator anim;
    private Button boton_volar;

    private bool ya_volo = false;
    public bool esta_vivo = true;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        GameObject objBoton = GameObject.FindGameObjectWithTag("btnVolar");
        if (objBoton != null)
        {
            boton_volar = objBoton.GetComponent<Button>();
            boton_volar.onClick.AddListener(VuelaPajaro);
        }
    }

    public void VuelaPajaro()
    {
        Debug.Log("¡El botón sí funciona!");
        if (esta_vivo)
        {
            ya_volo = true;
        }
    }

    void FixedUpdate()
    {
        if (!esta_vivo) return;

        Vector3 temporal = transform.position;
        temporal.x = temporal.x + (velocidad * Time.deltaTime);

        if (ya_volo)
        {
            ya_volo = false;
            rb.linearVelocity = new Vector2(0, fuerza_rebote);
            anim.SetTrigger("volando");
        }

        if (rb.linearVelocity.y >= 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            float angulo = Mathf.Lerp(0, -90, -rb.linearVelocity.y / divisorRotacion);
            transform.rotation = Quaternion.Euler(0, 0, angulo);
        }

        transform.position = temporal;
    }

    public float ObtenerPosicionEnX()
    {
        return transform.position.x;
    }
}