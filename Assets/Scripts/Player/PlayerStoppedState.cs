using UnityEngine;

// Player stops before game start and after depleting hp
public class PlayerStoppedState : IPlayerState
{
    private PlayerController player;

    public PlayerStoppedState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        
    }

    public void Update() { }

    public void TakeDamage() { }
    public void Move(float input) { }
    public void Dash() { }
    public void Exit() { }
}