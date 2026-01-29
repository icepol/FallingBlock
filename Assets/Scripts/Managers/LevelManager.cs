using System.Collections;
using pixelook;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelSetup[] levelSetups;
    
    public LevelSetup CurrentLevelSetup => levelSetups[Mathf.Clamp(GameState.Level - 1, 0, levelSetups.Length - 1)];
    
    private void OnEnable()
    {
        EventManager.AddListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.AddListener(Events.PLAYER_DIED, OnPlayerDied);
        EventManager.AddListener(Events.LEVEL_STARTED, OnLevelStarted);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.RemoveListener(Events.PLAYER_DIED, OnPlayerDied);
        EventManager.RemoveListener(Events.LEVEL_STARTED, OnLevelStarted);
            
    }

    private void OnGameStarted()
    {
        StartCoroutine(WaitAndIncreaseLevel());
    }
    
    private void OnLevelStarted()
    {
        StartCoroutine(WaitAndIncreaseLevel());
    }

    private void OnPlayerDied()
    {
        StartCoroutine(WaitAndGameOver());
    }
    
    private IEnumerator WaitAndGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        
        EventManager.TriggerEvent(Events.GAME_OVER);
    }
    
    private IEnumerator WaitAndIncreaseLevel()
    {
        yield return new WaitForSeconds(0.5f);
        
        GameState.Level += 1;
    }
}
