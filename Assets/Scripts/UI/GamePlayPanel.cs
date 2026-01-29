using System;
using System.Collections;
using pixelook;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayPanel : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private Text levelText;

    private void OnEnable()
    {
        EventManager.AddListener(Events.SCORE_CHANGED, OnScoreUpdated);
        EventManager.AddListener(Events.LEVEL_CHANGED, OnLevelChanged);
    }

    private void Start()
    {
        levelPanel.SetActive(false);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.SCORE_CHANGED, OnScoreUpdated);
        EventManager.RemoveListener(Events.LEVEL_CHANGED, OnLevelChanged);
    }

    private void OnScoreUpdated()
    {
        scoreText.text = GameState.Score.ToString();
    }
    
    private void OnLevelChanged()
    {
        levelPanel.SetActive(true);
        levelText.text = GameState.Level.ToString();
        
        StartCoroutine(WaitAndHideLevelPanel());
    }

    private IEnumerator WaitAndHideLevelPanel()
    {
        yield return new WaitForSeconds(1.5f);
        
        levelPanel.SetActive(false);
    }
}
