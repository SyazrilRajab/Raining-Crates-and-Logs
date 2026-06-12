using UnityEngine;

public class PlayerDashState : IPlayerState
{
    private PlayerController player;

    private float dashDuration = 0.2f;
    private float dashTimer;

    private float dashSpeed = 25f;

    public PlayerDashState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        Debug.Log("Player Dash");

        dashTimer = dashDuration;

        player.EnableDashTrail();
    }

    public void Update()
    {
        dashTimer -= Time.deltaTime;

        player.DashMove(dashSpeed);

        if (dashTimer <= 0f)
        {
            player.SetState(new PlayerActiveState(player));
        }
    }

    public void TakeDamage()
    {
        // iFrames
    }

    public void Move(float input) { }

    public void Dash() { }

    public void Exit()
    {
        player.DisableDashTrail();
    }
}