using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI & Camera References")]
    public GameObject PausePanel;
    public MonoBehaviour CinemachineInput; // Drag CinemachineInputAxisController here

    public static bool IsPaused = false;

    void Start()
    {
        IsPaused = false;
        if (PausePanel != null)
        {
            PausePanel.SetActive(false);
        }
    }

    void Update()
    {
        // Press Escape (or P) to toggle pause, as long as the player isn't on the Win/Death screen
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsPaused)
            {
                ResumeGame();
            }
            else if (Time.timeScale > 0f)
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        IsPaused = true;
        if (PausePanel != null) PausePanel.SetActive(true);
        if (CinemachineInput != null) CinemachineInput.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        IsPaused = false;
        if (PausePanel != null) PausePanel.SetActive(false);
        if (CinemachineInput != null) CinemachineInput.enabled = true;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartLevel()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game!"); // Confirms it works inside the Unity Editor
    }
}
