using pixelook;
using UnityEngine;
using Random = UnityEngine.Random;

public class Player : MonoBehaviour
{
    [SerializeField] private float sideForce = 1;
    [SerializeField] private float jumpForce = 10;
    [SerializeField] private float maxJumpSpeed = 5;
    [SerializeField] private float maxFallingSpeed = 5;
    
    [SerializeField] private float rotationForce = 10;
    
    [SerializeField] private ParticleSystem deathParticles;
    
    private Rigidbody _rigidbody;
    
    private bool _isFallingRight;
    private bool _isGameRunning;
    private float _originalY;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    private void OnEnable()
    {
        EventManager.AddListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.AddListener(Events.PLAYER_DIED, OnPlayerDied);
    }

    private void Start()
    {
        _rigidbody.isKinematic = true;
    }

    void Update()
    {
        if (!_isGameRunning) return;
        
        if (Input.anyKeyDown)
        {
            Jump();
        }
        
        GameState.Height = Mathf.Max(transform.position.y - _originalY, GameState.Height);
    }

    private void FixedUpdate()
    {
        if (!_isGameRunning) return;
        
        var velocity = _rigidbody.linearVelocity;
        
        velocity.y = Mathf.Clamp(velocity.y, -maxFallingSpeed, maxJumpSpeed);
        
        _rigidbody.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        var deathArea = other.GetComponent<DeathArea>();
        if (deathArea != null)
            OnDeathAreaContact();
        
        var wall = other.GetComponent<Wall>();
        if (wall != null)
            OnWallContact();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.RemoveListener(Events.PLAYER_DIED, OnPlayerDied);
    }

    private void OnDeathAreaContact()
    {
        EventManager.TriggerEvent(Events.PLAYER_DIED);
    }

    private void OnWallContact()
    {
        EventManager.TriggerEvent(Events.PLAYER_DIED);
    }

    private void OnGameStarted()
    {
        _originalY = transform.position.y;
        
        _isGameRunning = true;
        _rigidbody.isKinematic = false;
        
        _isFallingRight = Random.Range(0, 2) == 0;
        
        Jump();
    }

    private void OnPlayerDied()
    {
        Instantiate(deathParticles, transform.position, Quaternion.identity);
        
        Destroy(gameObject);
    }

    private void Jump()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
            
        var force = new Vector3((_isFallingRight ? 1 : -1) * sideForce, jumpForce, 0);
        _rigidbody.AddForce(force, ForceMode.VelocityChange);

        var rotation = new Vector3(0, 0, (_isFallingRight ? -1 : 1) * rotationForce);
        _rigidbody.AddTorque(rotation, ForceMode.VelocityChange);
            
        _isFallingRight = !_isFallingRight;
        
        EventManager.TriggerEvent(Events.PLAYER_JUMPED);
    }
}
