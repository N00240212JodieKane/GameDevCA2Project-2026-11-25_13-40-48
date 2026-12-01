using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int HealAmount = 3;
    public float SpinSpeed = 90f;

    private GameBehavior _gameManager;

    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }

    void Update()
    {
        // Makes the pickup spin slowly so it stands out
        transform.Rotate(Vector3.up * SpinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the object touching the pickup is the Player
        if (other.GetComponent<PlayerBehavior>() != null)
        {
            // Only pick it up if the player isn't already at full health
            if (_gameManager.HP < _gameManager.MaxHP)
            {
                _gameManager.HP += HealAmount;
                _gameManager.ProgressText.text = "Health restored!";
                Destroy(gameObject);
            }
        }
    }
}
