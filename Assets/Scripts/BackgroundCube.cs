using DG.Tweening;
using UnityEngine;

public class BackgroundCube : MonoBehaviour
{
    [SerializeField] private float moveDuration = 1f;
    [SerializeField] private float moveDurationVariance = 0.5f;
    [SerializeField] private float moveDistance = 5f;
    [SerializeField] private float waitDuration = 0.25f;
    
    private void Start()
    {
        
        transform.DOMoveZ(transform.position.z + moveDistance, moveDuration + Random.Range(-moveDurationVariance, moveDurationVariance))
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.OutSine);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
