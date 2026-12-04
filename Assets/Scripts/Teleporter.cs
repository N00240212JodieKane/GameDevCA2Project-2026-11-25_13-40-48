using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    [Header("Teleport Settings")]
    public bool IsUnlocked = false;
    public bool LoadNextScene = true;
    public string NextSceneName = "Level_2"; // Exact name of your 2nd level scene
    public Transform Destination; // Optional: used only if LoadNextScene is unchecked

    [Header("Visual Feedback")]
    public Material LockedMaterial;
    public Material UnlockedMaterial;

    private Renderer _renderer;
    private GameBehavior _gameManager;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();

        // Start in locked appearance
        if (_renderer != null && LockedMaterial != null)
        {
            _renderer.material = LockedMaterial;
        }
    }

    public void UnlockTeleporter()
    {
        IsUnlocked = true;

        if (_renderer != null && UnlockedMaterial != null)
        {
            _renderer.material = UnlockedMaterial;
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
                    _gameManager.ProgressText.text = "Teleporter locked! Collect all " + _gameManager.MaxItems + " items first!";
                }
                return;
            }

            // Teleporter is unlocked!
            if (LoadNextScene)
            {
                SceneManager.LoadScene(NextSceneName);
            }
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
