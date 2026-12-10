using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    [Header("Teleport Settings")]
    public bool IsUnlocked = false;
    public string LockedMessage = "Teleporter locked! Defeat the boss first!";

    [Header("Action When Unlocked (Pick One)")]
    public GameObject VictoryPanel;       // Assign this in Level 2 to show your Victory Panel
    public bool LoadNextScene = false;    // Check this in Level 1 to load Level 2
    public string NextSceneName = "Level2";
    public Transform Destination;         // Optional same-scene warp

    [Header("Visual Feedback")]
    public Material LockedMaterial;
    public Material UnlockedMaterial;

    private Renderer _renderer;
    private GameBehavior _gameManager;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();

        if (_renderer != null && LockedMaterial != null)
        {
            _renderer.material = LockedMaterial;
        }

        if (VictoryPanel != null)
        {
            VictoryPanel.SetActive(false);
        }
    }

    public void UnlockTeleporter()
    {
        IsUnlocked = true;

        if (_renderer != null && UnlockedMaterial != null)
        {
            _renderer.material = UnlockedMaterial;
        }

        if (_gameManager != null && _gameManager.ProgressText != null)
        {
            _gameManager.ProgressText.text = "Teleporter unlocked!";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerBehavior>() != null)
        {
            if (!IsUnlocked)
            {
                if (_gameManager != null && _gameManager.ProgressText != null)
                {
                    _gameManager.ProgressText.text = LockedMessage;
                }
                return;
            }

            // 1. Open Victory Panel (Level 2 finale)
            if (VictoryPanel != null)
            {
                VictoryPanel.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
            }
            // 2. Load Next Scene (Level 1 -> Level 2)
            else if (LoadNextScene)
            {
                SceneManager.LoadScene(NextSceneName);
            }
            // 3. Same-scene warp
            else if (Destination != null)
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.position = Destination.position;
                    rb.linearVelocity = Vector3.zero;
                }
                other.transform.position = Destination.position;
            }
        }
    }
}
