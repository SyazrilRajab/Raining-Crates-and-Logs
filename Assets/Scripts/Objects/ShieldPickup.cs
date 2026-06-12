using UnityEngine;

public class ShieldPickup : MonoBehaviour, ICollectibleEffect
{
    public void Apply(PlayerController player)
    {
        player.EnableShield();

        Debug.Log("Shield enabled");
    }
}