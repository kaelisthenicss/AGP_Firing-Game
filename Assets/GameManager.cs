using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private Transform player;
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private PopAnimator scorePopAnimator;

    public bool IsGameOver { get; private set; }

    private int score;
    private int enemyCount;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        finalScoreText.gameObject.SetActive(false);
    }

    public void RegisterEnemy()
    {
        enemyCount++;
    }

    public void EnemyKilled()
    {
        enemyCount--;

        if (enemyCount <= 0)
        {
            EndGame();
        }
    }

    public void AddScore(Vector3 enemyPosition)
    {
        float distance = Vector3.Distance(player.position, enemyPosition);

        int points = Mathf.RoundToInt((maxDistance - distance) * 10f);
        points = Mathf.Max(points, 1);

        score += points;
    }

    private void EndGame()
    {
        IsGameOver = true;

        finalScoreText.text = "Final Score: " + score;
        finalScoreText.gameObject.SetActive(true);

        if (scorePopAnimator != null)
        {
            scorePopAnimator.TriggerPopAnimation();
        }
    }
}
