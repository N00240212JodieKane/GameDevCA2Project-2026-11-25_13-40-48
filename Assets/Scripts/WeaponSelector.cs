using UnityEngine;

public class WeaponSelector : MonoBehaviour
{
    public GameObject WeaponSelectPanel;
    public PlayerBehavior Player;

    void Start()
    {
        if (Player == null)
        {
            Player = FindFirstObjectByType<PlayerBehavior>();
        }

        if (WeaponSelectPanel != null)
        {
            WeaponSelectPanel.SetActive(true);
            Time.timeScale = 0f; // Pause the boss while picking your gun
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ChooseStandardGun()
    {
        if (Player != null) Player.EquipNewGun(false);
        CloseMenu();
    }

    public void ChooseNewGun()
    {
        if (Player != null) Player.EquipNewGun(true);
        CloseMenu();
    }

    private void CloseMenu()
    {
        if (WeaponSelectPanel != null) WeaponSelectPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
