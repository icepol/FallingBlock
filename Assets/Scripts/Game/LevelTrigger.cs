using pixelook;
using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player != null)
            EventManager.TriggerEvent(Events.LEVEL_STARTED);
    }
}
