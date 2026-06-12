using UnityEngine;

public class HitGroundState : IState
{
    private Obstacles obstacle;

    public HitGroundState(Obstacles obstacle)
    {
        this.obstacle = obstacle;
    }

    public void Enter()
    {
        GameEvents.OnScoreAdd?.Invoke(obstacle.PointValue);
        obstacle.DestroySelf();
    }

    public void Update() { }
    public void Exit() { }
}
