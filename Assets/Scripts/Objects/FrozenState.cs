using UnityEngine;

public class FrozenState : IState
{
    private Obstacles obstacle;

    public FrozenState(Obstacles obstacle)
    {
        this.obstacle = obstacle;
    }

    public void Enter()
    {
        var rb = obstacle.Rigidbody;

        if (rb == null) return;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    public void Update() { }
    public void Exit() { }
}
