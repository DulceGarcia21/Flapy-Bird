using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections; // OBLIGATORIO para manejar los temporizadores

public class Player : MonoBehaviour
{
    public static Player instancia;

    [SerializeField] private float velocidad = 3.0f;
    [SerializeField] private float fuerza_rebote = 5.0f;
    [SerializeField] private float divisorRotacion = 21f;

    private Rigidbody2D rb;
    private Animator anim;
    private Button boton_volar;
    private SpriteRenderer sr; // Para hacer el efecto de parpadeo

    private bool ya_volo = false;
    public bool esta_vivo = true;

    // --- ESTADOS DE PODERES ---
    private bool esInvulnerable = false;
    private bool puntosDobles = false;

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
        sr = GetComponent<SpriteRenderer>(); // Inicializamos el renderizador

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
        if (!esta_vivo) return;

        // 1. PUNTOS (Tubo central)
        if (objetoColisionado.gameObject.tag == "tubo grupo")
        {
            score += puntosDobles ? 2 : 1; // Si hay puntos dobles suma 2, sino 1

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

        // 2. PODER INVULNERABILIDAD
        if (objetoColisionado.gameObject.tag == "PoderInvulnerable")
        {
            objetoColisionado.gameObject.SetActive(false); // Oculta el poder de la pantalla
            StartCoroutine(RutinaInvulnerabilidad());
        }

        // 3. PODER PUNTOS DOBLES
        if (objetoColisionado.gameObject.tag == "PoderPuntos")
        {
            objetoColisionado.gameObject.SetActive(false); // Oculta el poder de la pantalla
            StartCoroutine(RutinaPuntosDobles());
        }
    }

    void OnCollisionEnter2D(Collision2D objetoColisionado)
    {
        if (!esta_vivo) return;

        if (objetoColisionado.gameObject.tag == "piso" || objetoColisionado.gameObject.tag == "tubo")
        {
            // Si es invulnerable y choca con un TUBO, ignoramos la muerte
            // (Con el piso sí muere siempre para evitar caer al vacío infinito)
            if (esInvulnerable && objetoColisionado.gameObject.tag == "tubo")
            {
                return; // Corta la ejecución, el pájaro sobrevive y resbala por el tubo
            }

            esta_vivo = false;
            anim.SetTrigger("muere");

            if (reproductor != null && sonidoMuerte != null)
            {
                reproductor.clip = sonidoMuerte;
                reproductor.Play();
            }

            ControladorPausa controlador = FindObjectOfType<ControladorPausa>();
            if (controlador != null) controlador.MostrarGameOver();
        }
    }

    void ActualizarUI()
    {
        if (txtScore != null) txtScore.text = "Puntuación actual: " + score.ToString();
        if (txtHighScore != null) txtHighScore.text = "Record: " + highScore.ToString();
    }

    // --- TEMPORIZADORES DE PODERES ---
    IEnumerator RutinaInvulnerabilidad()
    {
        esInvulnerable = true;
        float tiempoRestante = 5.0f;

        // Efecto retro de parpadeo continuo
        while (tiempoRestante > 0)
        {
            sr.enabled = !sr.enabled; // Apaga y prende la imagen
            yield return new WaitForSeconds(0.15f); // Velocidad del parpadeo
            tiempoRestante -= 0.15f;
        }

        sr.enabled = true; // Asegura que quede visible al terminar
        esInvulnerable = false;
    }

    IEnumerator RutinaPuntosDobles()
    {
        puntosDobles = true;
        // Opcional: podrías cambiar el color del pájaro aquí usando sr.color = Color.yellow;

        yield return new WaitForSeconds(10.0f); // Espera 10 segundos

        puntosDobles = false;
        // Si cambiaste el color, devuélvelo aquí usando sr.color = Color.white;
    }
}