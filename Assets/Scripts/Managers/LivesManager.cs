using TMPro;
using UnityEngine;

public class LivesManager : MonoBehaviour
{
    public TextMeshProUGUI livesText;

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnHealthChanged += UpdateLives;
        GameEvents.OnRestart += ResetLives;
    }

    void OnDisable()
    {
        GameEvents.OnHealthChanged -= UpdateLives;
        GameEvents.OnRestart -= ResetLives;
    }

    void UpdateLives(int hp)
    {
        Debug.Log("Updating lives: " + hp);
        livesText.text = "Lives: " + hp;
    }

    void ResetLives()
    {
        UpdateLives(3);

    }
}