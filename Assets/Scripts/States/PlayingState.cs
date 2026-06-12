using UnityEngine;

public class PlayingState : IGameState
{
    private int difficulty;

    public PlayingState(int difficulty)
    {
        this.difficulty = difficulty;
    }

    public void Enter()
    {
        Time.timeScale = 1f;
    }

    public void Exit() { }
}