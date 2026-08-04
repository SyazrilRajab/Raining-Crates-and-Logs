using TMPro;
using UnityEngine;

public class LivesManager : MonoBehaviour
{
    public TextMeshProUGUI livesText;
    [SerializeField] private PlayerController player;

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
        livesText.text = "Lives: " + hp + "/" + player.MaxHP;
    }

    void ResetLives()
    {
        UpdateLives(player.MaxHP);
    }
}