using pixelook;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    
    [SerializeField] private float offsetX;
    [SerializeField] private float offsetY;
    
    [SerializeField] private float smoothX;
    [SerializeField] private float smoothY;
    
    [SerializeField] private bool forwardOnly;
    [SerializeField] private bool upOnly;
    
    [SerializeField] private bool keepYOffset = true;
    [SerializeField] private bool lockYAxis = false;
    [SerializeField] private bool followY = false;
    
    [SerializeField] private bool keepXOffset = true;
    [SerializeField] private bool lockXAxis = false;
    
    private Vector2 _velocity;
    private Rigidbody _targetBody;

    private float _width;
    private float _height;
    
    private float _originalZ;
    private float _offsetY;

    private bool _isFollowing;

    private void Awake()
    {
        EventManager.AddListener(Events.PLAYER_DIED, OnPlayerDied);
        EventManager.AddListener(Events.GAME_OVER, OnGameOver);
    }

    private void Start()
    {
        _height = Camera.main.orthographicSize * 2f;
        _width = _height * Camera.main.aspect;
        
        _targetBody = target.GetComponent<Rigidbody>();

        _originalZ = transform.position.z;
        _offsetY = keepYOffset ? target.position.y - transform.position.y : 0f;

        _isFollowing = true;
    }

    private void OnDestroy()
    {
        EventManager.RemoveListener(Events.PLAYER_DIED, OnPlayerDied);
        EventManager.RemoveListener(Events.GAME_OVER, OnGameOver);
    }

    private void LateUpdate() {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if (!_isFollowing)
            return;
        
        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = target.position;

        var velocity = _targetBody.linearVelocity;

        var targetX = targetPosition.x + velocity.x * 0.5f;
        targetX = forwardOnly ? Mathf.Max(targetX, currentPosition.x) : targetX;

        var targetY = followY ? targetPosition.y + offsetY - _offsetY : currentPosition.y;
        targetY = upOnly ? Mathf.Max(targetY, currentPosition.y) : targetY;

        var x = lockXAxis
            ? currentPosition.x
            : Mathf.SmoothDamp(currentPosition.x, targetX, ref _velocity.x, smoothX) + offsetX;


        var y = lockYAxis
            ? currentPosition.y
            : Mathf.SmoothDamp(currentPosition.y, targetY, ref _velocity.y, smoothY) + offsetY;
        
        transform.position = new Vector3(x, y, _originalZ);
    }

    private void OnPlayerDied()
    {
        _isFollowing = false;
    }

    private void OnGameOver()
    {
        _isFollowing = false;
    }
}