using UnityEngine;

public class PauseState : IGameState
{
    public void Enter()
    {
        Time.timeScale = 0f; // ⏸ freeze game
    }

    public void Exit()
    {
        Time.timeScale = 1f; // ▶ resume game
    }
}