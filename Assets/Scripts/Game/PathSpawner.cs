using UnityEngine;

public class PathSpawner : MonoBehaviour
{
    [SerializeField] private float firstSpawnPosition = 10;
    [SerializeField] private float spawnDistance = 10;
    
    [SerializeField] private int levelStartSegmentsCount = 1;
    [SerializeField] private PathSegment levelStartSegment;
    
    [SerializeField] private PathSegment levelTriggerSegment;
    
    private Camera _camera;
    private LevelManager _levelManager;
    
    private float _nextSpawnPositionY;
    private float _nextSpawnPositionX;
    
    private int _nextLevelTriggerPosition;
    
    private int _segmentsSpawned;

    private void Awake()
    {
        _camera = Camera.main;
        _levelManager = FindFirstObjectByType<LevelManager>(FindObjectsInactive.Exclude);
        
        _nextSpawnPositionY = firstSpawnPosition;
        _nextSpawnPositionX = transform.position.x;
    }

    private void Start()
    {
        _nextLevelTriggerPosition = _levelManager.CurrentLevelSetup.levelLength;
    }
    
    private void FixedUpdate()
    {
        SpawnIfNecessary();
    }
    
    void SpawnIfNecessary()
    {
        if (_camera.transform.position.y + spawnDistance < _nextSpawnPositionY)
            return;
        
        PathSegment selectedSegment;

        if (_segmentsSpawned < levelStartSegmentsCount)
        {
            selectedSegment = levelStartSegment;
        }
        else if (_nextLevelTriggerPosition <= 0)
        {
            selectedSegment = levelTriggerSegment;
            _nextLevelTriggerPosition = _levelManager.CurrentLevelSetup.levelLength;
        }
        else
        {
            selectedSegment = _levelManager.CurrentLevelSetup.pathSegments[Random.Range(0, _levelManager.CurrentLevelSetup.pathSegments.Length)];
            _nextLevelTriggerPosition--;
        }
 
        _nextSpawnPositionY += selectedSegment.Height;
        
        var segment = Instantiate(selectedSegment, new Vector3(_nextSpawnPositionX, _nextSpawnPositionY, 0), Quaternion.identity);
        segment.transform.SetParent(transform);

        _nextSpawnPositionX += segment.XShift;
        _segmentsSpawned++;
    }
}
