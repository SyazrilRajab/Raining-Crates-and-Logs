using UnityEngine;

public class FreezePickup : MonoBehaviour, ICollectibleEffect
{
    [SerializeField] private float freezeDuration = 3f;

    public void Apply(PlayerController player)
    {
        player.StartCoroutine(FreezeRoutine());
    }

    private System.Collections.IEnumerator FreezeRoutine()
    {
        Debug.Log("Freeze started");

        GameEvents.OnFreezeObstacles?.Invoke();

        yield return new WaitForSeconds(freezeDuration);

        GameEvents.OnUnfreezeObstacles?.Invoke();

        Debug.Log("Freeze ended");
    }
}