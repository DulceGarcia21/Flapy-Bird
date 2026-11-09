using UnityEngine;

public class CamaraScript : MonoBehaviour
{
    public float offsetX = 2.5f;

    void Update()
    {
        
        if (Player.instancia != null && Player.instancia.esta_vivo)
        {
            MueveCamara(); 
        }
    }

    void MueveCamara()
    {
        Vector3 temporal = transform.position; 
        

        temporal.x = Player.instancia.ObtenerPosicionEnX() + offsetX; 
        

        transform.position = temporal; 
    }
}