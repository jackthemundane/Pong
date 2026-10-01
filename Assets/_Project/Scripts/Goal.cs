using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private Player scoringPlayer;
    [SerializeField] private GameManager gameManager;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Ball _))
        {
            gameManager.ScorePoint(scoringPlayer);
            gameManager.UpdateScoreText();
        }
    }
}
