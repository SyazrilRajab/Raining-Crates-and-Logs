using UnityEngine;

public class GameOverState : IGameState
{
    public void Enter()
    {
        Debug.Log("Game Over State");
    }

    public void Exit() 
    {

    }
}