using UnityEngine;

public class ResetTransform : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 1;
    
    private Transform _transform;

    private void Update()
    {
        var currentRotation = transform.localRotation;
        
        currentRotation.x = 0;
        currentRotation.y = 0;
        currentRotation.z = Mathf.MoveTowardsAngle(currentRotation.z, 0, rotationSpeed * Time.deltaTime);
        
        transform.localRotation = currentRotation;
    }
}
