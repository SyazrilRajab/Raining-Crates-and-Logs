using UnityEngine;

public class DoubleScorePickup : MonoBehaviour, ICollectibleEffect
{
    public void Apply(PlayerController player)
    {
        ScoreManager scoreManager =
            FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            scoreManager.AddMultiplierStack();
        }
    }
}