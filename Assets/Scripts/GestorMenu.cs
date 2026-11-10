using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestorMenu : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelPrincipal;
    public GameObject panelOpciones;
    public GameObject panelCreditos;

    [Header("Audio del Menú")]
    public AudioSource musicaMenu;

    void Start()
    {
        // Resetea el tiempo por si vienes de un Game Over y muestra solo el menú principal
        Time.timeScale = 1f;
        panelPrincipal.SetActive(true);
        panelOpciones.SetActive(false);
        panelCreditos.SetActive(false);

        // Carga las opciones guardadas (o pone valores por defecto)
        float volumen = PlayerPrefs.GetFloat("VolumenGlobal", 1f);
        int musicaOn = PlayerPrefs.GetInt("MusicaEncendida", 1);

        AudioListener.volume = volumen;
        if (musicaMenu != null) musicaMenu.mute = (musicaOn == 0); 
    }


    public void IniciarJuego()
    {
        
        SceneManager.LoadScene("SampleScene");
    }

    public void MostrarOpciones() { panelPrincipal.SetActive(false); panelOpciones.SetActive(true); }
    public void OcultarOpciones() { panelOpciones.SetActive(false); panelPrincipal.SetActive(true); }

    public void MostrarCreditos() { panelPrincipal.SetActive(false); panelCreditos.SetActive(true); }
    public void OcultarCreditos() { panelCreditos.SetActive(false); panelPrincipal.SetActive(true); }

    
    public void CambiarVolumen(float volumen)
    {
        AudioListener.volume = volumen;
        PlayerPrefs.SetFloat("VolumenGlobal", volumen);
    }

    public void AlternarMusica(bool encendida)
    {
        if (musicaMenu != null) musicaMenu.mute = !encendida;
        PlayerPrefs.SetInt("MusicaEncendida", encendida ? 1 : 0);
    }

    public void ElegirPista(int numeroDePista)
    {

        PlayerPrefs.SetInt("PistaSeleccionada", numeroDePista);
        Debug.Log("Pista " + numeroDePista + " seleccionada para el juego.");
    }
}