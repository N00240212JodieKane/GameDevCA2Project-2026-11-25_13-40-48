using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class BossBehavior : MonoBehaviour
{
    [Header("Boss Stats")]
    public int MaxHealth = 25;
    public float NormalSpeed = 4.5f;
    public float ChargeSpeed = 10f;
    public float ChargeInterval = 5f;
    public float ChargeDuration = 1.5f;

    [Header("UI & Teleporter References")]
    public HealthBar BossHealthBar;
    public Teleporter VictoryTeleporter;

    private int _currentHealth;
    private Transform _player;
    private NavMeshAgent _agent;
    private float _chargeTimer;
    private bool _isCharging = false;

    void Start()
    {
        _currentHealth = MaxHealth;
        _agent = GetComponent<NavMeshAgent>();

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (_agent != null)
        {
            _agent.speed = NormalSpeed;
        }

        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
        }

        if (BossHealthBar != null)
        {
            BossHealthBar.SetMaxHealth(MaxHealth);
        }

        _chargeTimer = ChargeInterval;
    }

    void Update()
    {
        if (_currentHealth <= 0 || _agent == null || !_agent.isOnNavMesh)
            return;

        if (_player != null)
        {
            _agent.destination = _player.position;
        }

        _chargeTimer -= Time.deltaTime;
        if (_chargeTimer <= 0f)
        {
            if (!_isCharging)
            {
                _isCharging = true;
                _agent.speed = ChargeSpeed;
                _chargeTimer = ChargeDuration;
            }
            else
            {
                _isCharging = false;
                _agent.speed = NormalSpeed;
                _chargeTimer = ChargeInterval;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.StartsWith("Bullet") || other.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.StartsWith("Bullet") || collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        if (_currentHealth <= 0) return;

        _currentHealth -= damage;

        if (BossHealthBar != null)
        {
            BossHealthBar.SetHealth(_currentHealth);
        }

        if (_currentHealth <= 0)
        {
            DefeatBoss();
        }
    }

    void DefeatBoss()
    {
        if (BossHealthBar != null)
        {
            BossHealthBar.gameObject.SetActive(false);
        }

        if (VictoryTeleporter != null)
        {
            VictoryTeleporter.UnlockTeleporter();
        }

        Destroy(gameObject);
    }
}
