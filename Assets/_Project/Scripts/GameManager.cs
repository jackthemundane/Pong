using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    private int leftScore = 0;
    private int rightScore = 0;

    [SerializeField] private TextMeshProUGUI leftScoreText;
    [SerializeField] private TextMeshProUGUI rightScoreText;
    [SerializeField] private Ball ball;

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

        float serveDirection = player == Player.Left ? 1f : -1f;

        ball.ResetBall(serveDirection);
    }

    public void UpdateScoreText()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }
}
