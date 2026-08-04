using UnityEngine;

public class StickyObstacle : ObstacleBase
{
    [SerializeField] private int dashesToRemove = 2;
    private PlayerController attachedPlayer;
    [SerializeField] private Vector3 attachOffset = new Vector3(0.5f, 0f, 0f);
    void LateUpdate()
    {
        if (attachedPlayer == null)
            return;

        transform.position = attachedPlayer.transform.position + attachOffset;
    }
    protected override void OnHitPlayer(PlayerController player)
    {
        attachedPlayer = player;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        if (col != null)
            col.enabled = false;
        transform.SetParent(player.transform);
        player.AttachSticky(this);
        transform.localPosition = Vector3.right * 0.5f;
        transform.localScale *= 0.6f;
    }
    public void OnDash()
    {
        dashesToRemove--;
        if (dashesToRemove <= 0)
        {
            RemoveSticky();
        }
    }
    private void RemoveSticky()
    {
        attachedPlayer.RemoveSticky(this);
    }
    private void OnDestroy()
    {
        
    }
}
