using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leftScoreText;
    [SerializeField] private TextMeshProUGUI rightScoreText;
    [SerializeField] private Ball ball;
    [SerializeField] private int winningScore = 11;
    [SerializeField] private TextMeshProUGUI winText;

    private int leftScore = 0;
    private int rightScore = 0;

    void Start()
    {
        UpdateScoreText();
    }

    public void ScorePoint(Player player)
    {
        switch (player)
        {
            case Player.Left:
                leftScore++;
                break;
            case Player.Right:
                rightScore++;
                break;
        }

        int scorerScore = player == Player.Left ? leftScore : rightScore;

        if (scorerScore >= winningScore)
        {
            EndGame(player);
            return;
        }

        float serveDirection = player == Player.Left ? 1f : -1f;

        ball.ResetBall(serveDirection);
    }

    private void EndGame(Player player)
    {
        winText.text = $"{player} WINS".ToUpper();
        winText.gameObject.SetActive(true);
        ball.gameObject.SetActive(false);
    }

    public void UpdateScoreText()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }
}
