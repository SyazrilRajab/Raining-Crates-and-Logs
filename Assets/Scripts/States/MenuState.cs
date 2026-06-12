using UnityEngine;

public class MenuState : IGameState
{
    public void Enter()
    {
        Debug.Log("Menu State");
    }

    public void Exit() { }
}