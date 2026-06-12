using TMPro;
using UnityEngine;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    private int CurrentMultiplier => 1 + multiplierRank;

    [SerializeField] private float baseMultiplierDuration = 10f;
    [SerializeField] private float durationReductionPerRank = 0.1f;

    private int multiplierRank = 0;
    private Coroutine multiplierRoutine;
    public TextMeshProUGUI scoreText;
    public bool isGameActive = false;
    private int score;

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStart += StartGame;
        GameEvents.OnGameOver += EndGame;
        GameEvents.OnScoreAdd += AddScore;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= StartGame;
        GameEvents.OnGameOver -= EndGame;
        GameEvents.OnScoreAdd -= AddScore;
    }

    void StartGame()
    {
        isGameActive = true;
        ResetScore();
    }

    void EndGame()
    {
        isGameActive = false;
    }
    void AddScore(int points)
    {
        if (!isGameActive) return;

        score += points * CurrentMultiplier;
        scoreText.text = "Score: " + score;
    }

    void ResetScore()
    {
        score = 0;
        scoreText.text = "Score: 0";
        if (multiplierRoutine != null)
        {
            StopCoroutine(multiplierRoutine);
            multiplierRoutine = null;
        }
        multiplierRank = 0;
        GameEvents.OnScoreMultiplierChanged?.Invoke(1);
    }
    public void AddMultiplierStack()
    {
        multiplierRank++;

        float duration = baseMultiplierDuration * Mathf.Pow(1f - durationReductionPerRank,multiplierRank - 1);

        if (multiplierRoutine != null)
        {
            StopCoroutine(multiplierRoutine);
        }

        multiplierRoutine =
            StartCoroutine(MultiplierRoutine(duration));

        GameEvents.OnScoreMultiplierChanged?.Invoke(
            CurrentMultiplier
        );

        Debug.Log(
            "Multiplier x" +
            CurrentMultiplier +
            " for " +
            duration +
            " seconds"
        );
    }
    private IEnumerator MultiplierRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);

        multiplierRank = 0;
        multiplierRoutine = null;

        GameEvents.OnScoreMultiplierChanged?.Invoke(1);

        Debug.Log("Multiplier expired");
    }
}