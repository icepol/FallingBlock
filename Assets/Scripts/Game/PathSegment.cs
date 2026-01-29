using UnityEngine;

public class PathSegment : MonoBehaviour
{
    [SerializeField] private float height;
    [SerializeField] private float xShift;
    
    [SerializeField] private float removerDistance;
    
    private Transform _cameraTransform;
    
    public float Height => height;

    public float XShift => xShift;

    private void Awake()
    {
        _cameraTransform = Camera.main.transform;
    }

    private void FixedUpdate()
    {
        if (_cameraTransform.position.y - transform.position.y > removerDistance)
            Destroy(gameObject);
    }
}
