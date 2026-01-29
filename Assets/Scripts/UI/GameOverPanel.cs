using pixelook;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text heightText;

    private void Start()
    {
        scoreText.text = GameState.Score.ToString();
        heightText.text = $"{GameState.Height:0}";
    }

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            EventManager.TriggerEvent(Events.RESTART_GAME);
        }
    }
}
