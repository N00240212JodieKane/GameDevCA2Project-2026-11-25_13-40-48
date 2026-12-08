using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    public Transform PatrolRoute;
    public List<Transform> Locations = new List<Transform>();
    public Transform Player;

    [Header("Health Settings")]
    public int MaxHealth = 3;
    private int _currentHealth;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;
    private bool _isChasing = false;

    void Start()
    {
        _currentHealth = MaxHealth;

        // Find Player
        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            Player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Could not find a GameObject named 'Player'!");
        }

        // Get NavMeshAgent
        _agent = GetComponent<NavMeshAgent>();

        if (_agent == null)
        {
            Debug.LogError("Enemy needs a NavMeshAgent!");
            enabled = false;
            return;
        }

        // Initialise patrol route
        InitializePatrolRoute();

        if (Locations.Count > 0)
        {
            // Start each enemy at a random waypoint so they don't all march in the same direction
            _locationIndex = Random.Range(0, Locations.Count);
            MoveToNextPatrolLocation();
        }
    }

    void Update()
    {
        if (_agent == null || !_agent.isOnNavMesh)
            return;

        if (_isChasing && Player != null)
        {
            _agent.destination = Player.position;
        }
        else if (!_agent.pathPending &&
                 _agent.remainingDistance <= _agent.stoppingDistance + 0.5f &&
                 Locations.Count > 0)
        {
            MoveToNextPatrolLocation();
        }
    }

    void InitializePatrolRoute()
    {
        if (PatrolRoute == null)
        {
            Debug.LogError("PatrolRoute is not assigned on " + gameObject.name);
            return;
        }

        Locations.Clear();

        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }

        if (Locations.Count == 0)
        {
            Debug.LogError("No patrol locations assigned!");
        }
    }

    void MoveToNextPatrolLocation()
    {
        if (Locations.Count == 0 || _agent == null || !_agent.isOnNavMesh)
            return;

        Vector3 targetPos = Locations[_locationIndex].position;

        // Snap the target position to the nearest valid point on the NavMesh
        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 15.0f, NavMesh.AllAreas))
        {
            _agent.destination = hit.position;
        }
        else
        {
            _agent.destination = targetPos;
        }

        // Pick a different random location next so enemies roam independently
        if (Locations.Count > 1)
        {
            int nextIndex = Random.Range(0, Locations.Count);
            while (nextIndex == _locationIndex)
            {
                nextIndex = Random.Range(0, Locations.Count);
            }
            _locationIndex = nextIndex;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (damageAmount <= 0 || _currentHealth <= 0)
            return;

        _currentHealth -= damageAmount;

        Debug.Log(gameObject.name + " took damage! Remaining health: " + _currentHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " defeated!");
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Enemy was hit by: " + collision.gameObject.name);

        if (collision.gameObject.name.StartsWith("Bullet") || collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);

        if (other.CompareTag("Player") || other.transform.root.name == "Player")
        {
            _isChasing = true;
            Debug.Log("Enemy detected!!!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.name == "Player")
        {
            _isChasing = false;
            Debug.Log("Player out of range, resume patrol");
            MoveToNextPatrolLocation();
        }
    }
}
