using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameBehavior : MonoBehaviour
{
    private int _itemsCollected = 0;
    private int _playerHP = 10;

    public int MaxHP = 10;
    public int MaxItems = 5;

    private string _ItemBaseText = "Items Collected: ";

    public TMP_Text ItemText, ProgressText;
    public HealthBar HealthBar;
    public Button WinButton;
    public Teleporter Teleporter;

    // Assign your new GameOverPanel here
    public GameObject GameOverPanel;

    void Start()
    {
        _playerHP = MaxHP;
        UpdateText(ItemText, _ItemBaseText, _itemsCollected);

        if (HealthBar != null)
        {
            HealthBar.SetMaxHealth(MaxHP);
        }

        if (WinButton != null)
        {
            WinButton.gameObject.SetActive(false);
        }

        // Hide Game Over screen at the start of the game
        if (GameOverPanel != null)
        {
            GameOverPanel.SetActive(false);
        }
    }

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            UpdateText(ItemText, _ItemBaseText, Items);

            if (_itemsCollected >= MaxItems)
            {
                if (ProgressText != null)
                {
                    ProgressText.text = "All " + MaxItems + " treasures collected! Teleporter unlocked on the lil hill beside the pizza store!";
                }
                if (Teleporter != null)
                {
                    Teleporter.UnlockTeleporter();
                }
            }
            else if (ProgressText != null)
            {
                ProgressText.text = "Treasure found, only " + (MaxItems - _itemsCollected) + " more to go!";
            }
        }
    }

    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = Mathf.Clamp(value, 0, MaxHP);
            
            if (HealthBar != null)
            {
                HealthBar.SetHealth(_playerHP);
            }

            if (_playerHP <= 0)
            {
                TriggerGameOver();
            }
        }
    }

    private void TriggerGameOver()
    {
        if (GameOverPanel != null)
        {
            GameOverPanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    private void UpdateText(TMP_Text textField, string baseText, int value)
    {
        if (textField != null)
        {
            textField.text = baseText + value;
        }
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
 // Make sure this matches your Title Screen scene name
    }
}
