using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text resultText; // shown when time runs out

    [Header("Settings")]
    public float gameDuration = 60f;

    private int score = 0;
    private int hits = 0;
    private float timeRemaining;
    private bool gameActive = true;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timeRemaining = gameDuration;
        if (resultText != null) resultText.gameObject.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (!gameActive) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (!gameActive) return;
        score += amount;
        hits++;
        UpdateUI();
    }

    private void EndGame()
    {
        gameActive = false;
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = $"Time's up!\nFinal Score: {score}\nTargets Hit: {hits}";
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
    }
}
