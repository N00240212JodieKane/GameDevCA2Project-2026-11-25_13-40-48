using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("First Level Scene Name")]
    public string FirstLevelName = "FPS"; // Change this to your Level 1 scene's exact name!

    void Start()
    {
        // Always ensure time is running and the cursor is unlocked on the title screen
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(FirstLevelName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game!");
    }
}
