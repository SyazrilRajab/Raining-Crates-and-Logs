using UnityEngine;

public class DoubleScorePickup : MonoBehaviour, ICollectibleEffect
{
    public void Apply(PlayerController player)
    {
        GameEvents.OnDoubleScoreCollected?.Invoke();
    }
}