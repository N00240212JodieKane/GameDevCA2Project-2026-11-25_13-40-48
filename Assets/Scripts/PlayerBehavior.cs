using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [Header("Movement & Look")]
    public float MoveSpeed = 10f;
    public float MouseSensitivity = 0.2f;
    public float JumpVelocity = 5f;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;

    [Header("Combat")]
    public GameObject Bullet;
    public float BulletSpeed = 40f;
    public Camera mainCamera;

    [Header("UI Dialogue")]
    public GameObject DialoguePanel;

    private float _vInput;
    private float _hInput;
    private float _cameraPitch = 0f;
    private bool _isJumping;
    private bool _isShooting;

    private Rigidbody _rb;
    private CapsuleCollider _col;
    private GameBehavior _gameManager;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // Automatically finds DialoguePanel if you forget to drag it into the Inspector
        if (DialoguePanel == null)
        {
            DialoguePanel = GameObject.Find("DialoguePanel");
        }

        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        _vInput = move.y;
        _hInput = move.x;
    }

    void Update()
    {
        // Check if DialoguePanel is currently open on screen
        bool isTalking = (DialoguePanel != null && DialoguePanel.activeInHierarchy);

        if (isTalking)
        {
            // Unlock cursor so you can click choices cleanly, and stop camera/shooting
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            return;
        }
        else if (Time.timeScale > 0f && Cursor.lockState != CursorLockMode.Locked)
        {
            // Re-lock cursor once dialogue closes (as long as game isn't paused on Win/Lose screen)
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Mouse Look
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue() * MouseSensitivity;

            // Rotate player left/right
            transform.Rotate(Vector3.up * mouseDelta.x);

            // Tilt camera up/down
            _cameraPitch -= mouseDelta.y;
            _cameraPitch = Mathf.Clamp(_cameraPitch, -80f, 80f);
            mainCamera.transform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        }

        if (Keyboard.current != null)
        {
            _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        if (Mouse.current != null)
        {
            _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        }
    }

    void FixedUpdate()
    {
        // Optional: Also prevent walking away while talking to an NPC
        if (DialoguePanel != null && DialoguePanel.activeInHierarchy)
        {
            return;
        }

        // Forward/Back + Left/Right Strafe movement
        Vector3 moveDir = (transform.forward * _vInput + transform.right * _hInput).normalized;
        _rb.MovePosition(_rb.position + moveDir * MoveSpeed * Time.fixedDeltaTime);

        // Jumping
        if (IsGrounded() && _isJumping)
        {
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
        }
        _isJumping = false;

        // Shooting
        if (_isShooting)
        {
            Vector3 spawnPos = mainCamera.transform.position + (mainCamera.transform.forward * 1.0f);
            GameObject newBullet = Instantiate(Bullet, spawnPos, mainCamera.transform.rotation);

            Collider bulletCol = newBullet.GetComponent<Collider>();
            if (bulletCol != null && _col != null)
            {
                Physics.IgnoreCollision(bulletCol, _col);
            }

            Rigidbody bulletRB = newBullet.GetComponent<Rigidbody>();
            if (bulletRB != null)
            {
                bulletRB.linearVelocity = mainCamera.transform.forward * BulletSpeed;
            }
        }
        _isShooting = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Player touched: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.name.StartsWith("Enemy") ||
            collision.transform.root.name.StartsWith("Enemy"))
        {
            _gameManager.HP -= 1;
            Debug.Log("Player took damage! Current HP: " + _gameManager.HP);
        }
    }

    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);
        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom, DistanceToGround, GroundLayer, QueryTriggerInteraction.Ignore);
    }
}
