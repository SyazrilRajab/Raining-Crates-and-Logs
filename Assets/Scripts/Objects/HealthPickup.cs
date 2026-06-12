using UnityEngine;

public class HealthPickup : MonoBehaviour, ICollectibleEffect
{
    [SerializeField] private int healAmount = 1;

    public void Apply(PlayerController player)
    {
        player.Heal(healAmount);

        Debug.Log("Player healed");
    }
}