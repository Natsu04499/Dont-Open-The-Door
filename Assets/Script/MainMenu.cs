using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("Démarrage du jeu...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("OnGame");
    }

    public void ExitGame()
    {
        Debug.Log("Fermeture du jeu...");
        Application.Quit();
    }
}
