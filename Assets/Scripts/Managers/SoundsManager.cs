using UnityEngine;

namespace pixelook
{
    public class SoundsManager : MonoBehaviour
    {
        [SerializeField] private Transform targetTransform;
        
        [SerializeField] private AudioClip playerJumpSounds;
        [SerializeField] private AudioClip playerDiedSounds;
        [SerializeField] private AudioClip pickupCollected;
        
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.spatialBlend = 0;
            _audioSource.bypassListenerEffects = true;
        }
        
        private void OnEnable()
        {
            EventManager.AddListener(Events.PLAYER_JUMPED, OnPlayerJumped);
            EventManager.AddListener(Events.PLAYER_DIED, OnPlayerDied);
            EventManager.AddListener(Events.PICKUP_COLLECTED, OnPickupCollected);
        }

        private void OnDisable()
        {
            EventManager.RemoveListener(Events.PLAYER_JUMPED, OnPlayerJumped);
            EventManager.RemoveListener(Events.PLAYER_DIED, OnPlayerDied);
            EventManager.RemoveListener(Events.PICKUP_COLLECTED, OnPickupCollected);
        }
        
        private void OnPlayerJumped()
        {
            PlaySound(playerJumpSounds);
        }
        
        private void OnPlayerDied()
        {
            PlaySound(playerDiedSounds);
        }
        
        private void OnPickupCollected()
        {
            PlaySound(pickupCollected);
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (clip && Settings.IsSfxEnabled)
                _audioSource.PlayOneShot(clip);
        }
        
        private void PlayRandomSound(AudioClip[] clips)
        {
            if (clips.Length == 0) return;

            var randomIndex = Random.Range(0, clips.Length);
            var clip = clips[randomIndex];

            if (clip && Settings.IsSfxEnabled)
                _audioSource.PlayOneShot(clip);
        }
    }
}