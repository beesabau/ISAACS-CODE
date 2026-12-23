using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private SceneController sceneController; 

    public void LoadGame() // to load the game scene
    {
        sceneController.LoadScene("Bar");
    }

    public void LoadSettings() // to load the game scene
    {
        sceneController.LoadScene("MenuSettings");
    }

    public void LoadCredits() // to load the game scene
    {
        sceneController.LoadScene("MenuCredits");
    }
    public void LoadMenu() // to load the game scene
    {
        sceneController.LoadScene("MainMenu");
    }

    public void QuitGame() // to load the game scene
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    public void LoadTutorial() // to load the tutorial scene
    {
        sceneController.LoadScene("Tutorial");
    }
}
