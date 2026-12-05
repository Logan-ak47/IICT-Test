using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows score, time left and the win/lose panel.
/// Event-driven: score and end panel update only when GameManager raises an event;
/// the timer text updates only when the displayed whole second changes.
/// </summary>
public class HUD : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timerText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text resultText;
    [SerializeField] private Button restartButton;

    private int lastShownSeconds = -1;

    private void Start()
    {
        restartButton.onClick.AddListener(() => GameManager.Instance.Restart());

        GameManager gm = GameManager.Instance;
        gm.ScoreChanged += OnScoreChanged;
        gm.StateChanged += OnStateChanged;

        // Draw the current values once (GameManager may have started before us).
        OnScoreChanged(gm.Score, gm.TotalTokens);
        OnStateChanged(gm.State);
    }

    private void OnDestroy()
    {
        // Always unsubscribe to avoid calls on a destroyed object.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ScoreChanged -= OnScoreChanged;
            GameManager.Instance.StateChanged -= OnStateChanged;
        }
    }

    private void Update()
    {
        // The timer changes every frame, but the text only needs to change once per second.
        int seconds = Mathf.CeilToInt(GameManager.Instance.TimeRemaining);
        if (seconds == lastShownSeconds) return;

        lastShownSeconds = seconds;
        timerText.text = "Time: " + seconds;
    }

    private void OnScoreChanged(int score, int total)
    {
        scoreText.text = "Tokens: " + score + " / " + total;
    }

    private void OnStateChanged(GameState state)
    {
        bool gameOver = state != GameState.Playing;
        resultPanel.SetActive(gameOver);
        if (gameOver)
        {
            resultText.text = state == GameState.Won ? "YOU WIN!" : "TIME'S UP!";
        }
    }
}
