using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenUrl : MonoBehaviour
{
    // La URL que deseas abrir
    public string url;

    public void AbrirUrl()
    {
        // Abre la URL en el navegador web predeterminado
        Application.OpenURL(url);
    }
}
