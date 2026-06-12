public interface IPlayerState
{
    void Enter();
    void Update();
    void Exit();
    void TakeDamage();
    void Move(float input);
    void Dash();
}