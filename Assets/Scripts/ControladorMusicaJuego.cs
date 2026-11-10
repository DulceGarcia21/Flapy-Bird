using UnityEngine;

public class ControladorMusicaJuego : MonoBehaviour
{
    public AudioSource reproductor;
    public AudioClip cancionPista1;
    public AudioClip cancionPista2;

    void Start()
    {
        // Leer configuración
        int pistaSeleccionada = PlayerPrefs.GetInt("PistaSeleccionada", 1);
        int musicaOn = PlayerPrefs.GetInt("MusicaEncendida", 1);
        float volumen = PlayerPrefs.GetFloat("VolumenGlobal", 1f);

        // Aplicar volumen global y mute
        AudioListener.volume = volumen;
        reproductor.mute = (musicaOn == 0);

        // Elegir la canción
        if (pistaSeleccionada == 1) reproductor.clip = cancionPista1;
        else if (pistaSeleccionada == 2) reproductor.clip = cancionPista2;

        // Reproducir
        if (reproductor.clip != null)
        {
            reproductor.Play();
        }
    }
}