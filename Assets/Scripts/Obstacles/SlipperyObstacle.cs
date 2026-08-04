using UnityEngine;

public class SlipperyObstacle : ObstacleBase
{
    private bool triggered = false;
    private bool hasLanded = false;
    protected override void OnHitGround()
    {
        hasLanded = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        if (col != null)
        {
            col.enabled = false;
        }

        Debug.Log("Bubble became slippery.");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;
        if (!other.TryGetComponent<PlayerController>(out var player))
            return;
        if (!hasLanded)
        {
            Destroy(gameObject);
            return;
        }
        triggered = true;
        Debug.Log("Player slipped!");
        float direction = player.LastInput;
        if (Mathf.Abs(direction) < 0.01f)
        {
            direction = 1f;
        }
        player.StartSliding(direction);
        Destroy(gameObject);
    }
}