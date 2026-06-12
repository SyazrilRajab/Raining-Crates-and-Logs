using UnityEngine;
/// <summary>
/// Handles obstacle collisions, state transitions,
/// freezing behavior, and destruction.
/// </summary>
public class Obstacles : MonoBehaviour
{
    // ========================
    // Components
    // ========================

    private Rigidbody obstacleRb;
    public Rigidbody Rigidbody => obstacleRb;
    private Collider obstacleCollider;

    // ========================
    // Visuals
    // ========================

    public ParticleSystem explosionParticle;

    // ========================
    // Gameplay
    // ========================

    [SerializeField] private int pointValue = 1;
    public int PointValue => pointValue;
    // Prevents multiple collision triggers
    private bool hasCollided;

    // ========================
    // State Machine
    // ========================

    private IState currentState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        obstacleRb = GetComponent<Rigidbody>();
        obstacleCollider = GetComponent<Collider>();
    }

    void OnEnable()
    {
        hasCollided = false;

        if (obstacleCollider != null)
            obstacleCollider.enabled = true;

        GameEvents.OnGameOver += OnGameOver;
        GameEvents.OnGameStart += OnGameStart;
        GameEvents.OnFreezeObstacles += Freeze;
        GameEvents.OnUnfreezeObstacles += Unfreeze;
    }

    void OnDisable()
    {
        GameEvents.OnGameOver -= OnGameOver;
        GameEvents.OnGameStart -= OnGameStart;
        GameEvents.OnFreezeObstacles -= Freeze;
        GameEvents.OnUnfreezeObstacles -= Unfreeze;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasCollided) return;

        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            // Ignore collisions while player is dashing
            if (player.IsDashing)
            {
                return;
            }
        }

        hasCollided = true;

        if (obstacleCollider != null)
        {
            obstacleCollider.enabled = false;
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            SetState(new HitGroundState(this));
        }
        else if (player != null)
        {
            player.TakeDamage();
            SetState(new HitPlayerState(this));
        }
    }
    public void SetState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
    
    void OnGameStart()
    {
        SetState(new FallingState(this));
    }

    void OnGameOver()
    {
        SetState(new FrozenState(this));
    }
    void Freeze()
    {
        SetState(new FrozenState(this));
    }

    void Unfreeze()
    {
        SetState(new FallingState(this));
    }
}
