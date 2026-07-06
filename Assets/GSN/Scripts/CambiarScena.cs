using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarScena : MonoBehaviour
{
    public void cambioScena(string nombreScena)
    {

        SceneManager.LoadScene(nombreScena);



    }
}
