using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonJugar : MonoBehaviour
{
    [Header("Nombre de la escena de juego")]
    public string nombreEscena;

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}