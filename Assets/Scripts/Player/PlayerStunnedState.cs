using UnityEngine;

// Player temporarily invulnerable after taking damage
public class PlayerStunnedState : IPlayerState
{
    private PlayerController player;
    private float stunTimer;
    private float stunDuration = 2f;

    public PlayerStunnedState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        Debug.Log("Player Stunned");
        stunTimer = stunDuration;
        player.StartDamageFlash();
    }

    public void Update()
    {
        stunTimer -= Time.deltaTime;

        if (stunTimer <= 0f)
        {
            player.SetState(new PlayerActiveState(player));
        }
    }

    public void TakeDamage()
    {
        // invulnerable while stunned
    }
    public void Move(float input) { }

    public void Dash() { }

    public void Exit() { }
}