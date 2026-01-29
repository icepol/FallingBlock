using pixelook;
using UnityEngine;
using Random = UnityEngine.Random;

public class Pickup : MonoBehaviour
{
    [SerializeField] private PickupModel[] models;
    [SerializeField] private ParticleSystem pickupEffect;
    
    [SerializeField] private float rotationSpeed = 1;
    
    private void Start()
    {
        var model = models[Random.Range(0, models.Length)];
        var modelInstance = Instantiate(model, transform.position, Quaternion.identity);
        modelInstance.transform.SetParent(transform);
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player != null)
            OnPlayerContact();
    }

    private void OnPlayerContact()
    {
        Instantiate(pickupEffect, transform.position, Quaternion.identity);

        GameState.PickupsCollected += 1;
        
        EventManager.TriggerEvent(Events.PICKUP_COLLECTED);
        
        Destroy(gameObject);
    }
}
