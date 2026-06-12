using UnityEngine;

public class FallingState : IState
{
    private Obstacles obstacle;

    public FallingState(Obstacles obstacle)
    {
        this.obstacle = obstacle;
    }

    public void Enter() 
    {
        Rigidbody rb = obstacle.GetComponent<Rigidbody>();

        if (rb == null) return;

        rb.isKinematic = false;
    }

    public void Update() 
    { 

    }

    public void Exit() 
    { 

    }
}
