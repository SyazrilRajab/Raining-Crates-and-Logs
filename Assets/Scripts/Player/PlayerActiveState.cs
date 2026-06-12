using UnityEngine;

// Player active as game starts or resumes
public class PlayerActiveState : IPlayerState
{
    private PlayerController player;

    public PlayerActiveState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {

    }

    public void Move(float input)
    {
        player.Move(input);
    }

    public void Update()
    {
        if (player.DashPressed && player.CanDash)
        {
            player.ConsumeDash();
            player.SetState(new PlayerDashState(player));
        }
    }

    public void Dash()
    {
        Debug.Log("Can Dash: " + player.CanDash);

        if (!player.CanDash)
            return;

        player.ConsumeDash();
        player.SetState(new PlayerDashState(player));
    }

    public void TakeDamage()
    {
        if (player.ConsumeShield())
        {
            Debug.Log("Shield blocked damage");
            return;
        }
        player.ApplyDamage(1);

        if (player.CurrentHP > 0)
        {
            player.SetState(new PlayerStunnedState(player));
        }
    }

    public void Exit() { }
}