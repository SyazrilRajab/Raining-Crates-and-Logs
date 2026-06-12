using UnityEngine;

public class HitPlayerState : IState
{
    private Obstacles obstacle;

    public HitPlayerState(Obstacles obstacle)
    {
        this.obstacle = obstacle;
    }

    public void Enter()
    {
        GameEvents.OnPlayerHit?.Invoke();

        // 💥 Spawn explosion ONLY on player hit
        if (obstacle.explosionParticle != null)
        {
            ParticleSystem ps = Object.Instantiate(
                obstacle.explosionParticle,
                obstacle.transform.position,
                obstacle.explosionParticle.transform.rotation
            );

            Object.Destroy(ps.gameObject, 5f); // 👈 cleanup after 5 seconds
        }

        obstacle.DestroySelf();
    }

    public void Update() { }
    public void Exit() { }
}