using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escenas

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // IMPORTANTE: Cambia "SampleScene" por el nombre exacto de tu escena donde está el juego
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); // Esto cerrará el .exe cuando lo compiles
    }
}