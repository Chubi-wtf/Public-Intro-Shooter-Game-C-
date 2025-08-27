using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void CargarEscenaJuego()
    {
        SceneManager.LoadScene("EscenaJuego");
    }
}