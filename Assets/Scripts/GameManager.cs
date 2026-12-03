using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Scores")]
    public int playerScore;
    public int enemyScore;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI scoreLabel;

    private void Update()
    {
        scoreLabel.text = playerScore + "-" + enemyScore;
    }

    public void UpdateScore(int playerIncrement, int enemyIncrement)
    {
        playerScore += playerIncrement;
        enemyScore += enemyIncrement;
    }
}
