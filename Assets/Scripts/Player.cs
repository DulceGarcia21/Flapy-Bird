using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    public int score = 0;
    public int highScore = 0;
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtHighScore;

    public AudioSource reproductor;
    public AudioClip sonidoVuela;
    public AudioClip sonidoPuntos;
    public AudioClip sonidoMuerte;

    void Awake()
    {
        if (instancia == null) instancia = this;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        GameObject objBoton = GameObject.FindGameObjectWithTag("btnVolar");
        if (objBoton != null)
        {
            boton_volar = objBoton.GetComponent<Button>();
            boton_volar.onClick.AddListener(VuelaPajaro);
        }

        highScore = PlayerPrefs.GetInt("MejorPuntaje", 0);
        ActualizarUI();
    }

    public void VuelaPajaro()
    {
        if (esta_vivo)
        {
            ya_volo = true;

            if (reproductor != null && sonidoVuela != null)
            {
                reproductor.clip = sonidoVuela;
                reproductor.Play();
            }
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

    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        if (objetoColisionado.gameObject.tag == "tubo grupo" && esta_vivo)
        {
            score++;

            if (score > highScore)
            {
                highScore = score;
                PlayerPrefs.SetInt("MejorPuntaje", highScore);
                PlayerPrefs.Save();
            }

            ActualizarUI();

            if (reproductor != null && sonidoPuntos != null)
            {
                reproductor.clip = sonidoPuntos;
                reproductor.Play();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D objetoColisionado)
    {
        if ((objetoColisionado.gameObject.tag == "piso" || objetoColisionado.gameObject.tag == "tubo") && esta_vivo)
        {
            esta_vivo = false;
            anim.SetTrigger("muere");

            if (reproductor != null && sonidoMuerte != null)
            {
                reproductor.clip = sonidoMuerte;
                reproductor.Play();
            }

            // Busca el controlador en la escena y enciende la pantalla de Game Over
            ControladorPausa controlador = FindObjectOfType<ControladorPausa>();
            if (controlador != null)
            {
                controlador.MostrarGameOver();
            }
        }
    }

    void ActualizarUI()
    {
        if (txtScore != null) txtScore.text = "Puntuación actual: " + score.ToString();
        if (txtHighScore != null) txtHighScore.text = "Record: " + highScore.ToString();
    }
}