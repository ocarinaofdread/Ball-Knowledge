using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int timeSeconds;
    public int playerScore;
    public int enemyScore;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI scoreLabel;
    [SerializeField] private TextMeshProUGUI timeLabel;

    private int minutes;
    private int seconds;
    private float timer;

    private bool gameOver;

    private void Awake()
    {
        seconds = timeSeconds % 60;
        minutes = timeSeconds / 60;
    }

    private void Update()
    {
        if (gameOver) return;

        scoreLabel.text = playerScore + "-" + enemyScore;
        timeLabel.text = string.Format("{0:D2}:{1:D2}", minutes, seconds);

        timer += Time.deltaTime;
        if (timer >= 1)
        {
            timer = 0;
            seconds--;

            if (seconds < 0)
            {
                seconds = 59;
                minutes--;

                if (minutes < 0)
                {
                    GameOver();
                }
            }
        }
    }

    public void UpdateScore(int playerIncrement, int enemyIncrement)
    {
        playerScore += playerIncrement;
        enemyScore += enemyIncrement;
    }

    public void GameOver()
    {
        gameOver = true;

        FindAnyObjectByType<ApplicationManager>().ChangeToEndScene(playerScore - enemyScore);
    }
}
