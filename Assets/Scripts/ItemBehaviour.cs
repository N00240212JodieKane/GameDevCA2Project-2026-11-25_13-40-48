using UnityEngine;

public class ItemBehaviour : MonoBehaviour
{
    public GameBehavior GameManager;

    void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }

    // Changed from OnCollisionEnter to OnTriggerEnter to match "Is Trigger"
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player" || other.GetComponent<PlayerBehavior>() != null)
        {
            Destroy(this.transform.gameObject);
            GameManager.Items += 1;
        }
    }
}
