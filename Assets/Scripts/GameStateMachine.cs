public class GameStateMachine
{
    private IGameState currentState;

    public void SetState(IGameState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }
}
