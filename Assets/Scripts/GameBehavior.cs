using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameBehavior : MonoBehaviour
{
    private int _itemsCollected = 0;
    private int _playerHP = 10;

    public int MaxHP = 10;
    public int MaxItems = 4;

    private string _ItemBaseText = "Items Collected: ";

    public TMP_Text ItemText, ProgressText;
    public HealthBar HealthBar;
    public Button WinButton;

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
    }

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            UpdateText(ItemText, _ItemBaseText, Items);
            Debug.Log($"Items: {_itemsCollected}");

            if (_itemsCollected >= MaxItems)
            {
                TriggerWin();
            }
            else
            {
                ProgressText.text = "Item found, only " + (MaxItems - _itemsCollected) + " more to go!";
            }
        }
    }

    public int HP
    {
        get { return _playerHP; }
        set
        {
            // Prevents HP from exceeding MaxHP or dropping below 0
            _playerHP = Mathf.Clamp(value, 0, MaxHP);
            
            if (HealthBar != null)
            {
                HealthBar.SetHealth(_playerHP);
            }

            Debug.LogFormat("Player Health: {0}", HP);

            if (_playerHP <= 0)
            {
                ProgressText.text = "You died! Try again!";
                if (WinButton != null)
                {
                    WinButton.gameObject.SetActive(true);
                }
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0f;
            }
        }
    }

    private void UpdateText(TMP_Text textField, string baseText, int value)
    {
        if (textField != null)
        {
            textField.text = baseText + value;
        }
    }

    private void TriggerWin()
    {
        ProgressText.text = "CONGRATS MY FRIENDS YOU WIN!!";
        
        if (WinButton != null)
        {
            WinButton.gameObject.SetActive(true);
        }
        
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
