using UnityEngine;

public class ObstacleBase : MonoBehaviour
{
    protected Rigidbody rb;
    protected Collider col;

    [SerializeField] protected int pointValue = 1;

    private bool hasCollided;
    private bool isDestroyed;
    protected bool isFrozen;

    private ObstaclePool obstaclePool;
    private GameObject poolPrefab;

    public int PointValue => pointValue;
    public Rigidbody Rigidbody => rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    protected virtual void OnEnable()
    {
        hasCollided = false;
        isDestroyed = false;
        isFrozen = false;

        if (col != null)
            col.enabled = true;

        GameEvents.OnRestart += DestroySelf;
        GameEvents.OnFreezeObstacles += Freeze;
        GameEvents.OnUnfreezeObstacles += Unfreeze;
        GameEvents.OnGameOver += OnGameOver;
    }

    protected virtual void OnDisable()
    {
        GameEvents.OnRestart -= DestroySelf;
        GameEvents.OnFreezeObstacles -= Freeze;
        GameEvents.OnUnfreezeObstacles -= Unfreeze;
        GameEvents.OnGameOver -= OnGameOver;
    }

    public void SetPool(ObstaclePool pool, GameObject prefab)
    {
        obstaclePool = pool;
        poolPrefab = prefab;
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (hasCollided || isDestroyed)
            return;

        if (collision.gameObject.TryGetComponent<PlayerController>(out var player))
        {
            if (player.IsDashing)
            {
                DestroySelf();
                return;
            }

            hasCollided = true;
            OnHitPlayer(player);
            return;
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            hasCollided = true;
            OnHitGround();
        }
    }

    protected virtual void OnHitGround()
    {
        GameEvents.OnScoreAdd?.Invoke(pointValue);
        DestroySelf();
    }

    protected virtual void OnHitPlayer(PlayerController player)
    {
        GameEvents.OnPlayerHit?.Invoke();
        player.TakeDamage();
        DestroySelf();
    }

    protected virtual void Freeze()
    {
        if (isDestroyed)
            return;

        isFrozen = true;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        OnFrozen();
    }

    protected virtual void Unfreeze()
    {
        if (isDestroyed)
            return;

        isFrozen = false;

        if (rb != null)
        {
            rb.isKinematic = false;
        }

        OnUnfrozen();
    }

    protected virtual void OnGameOver()
    {
        Freeze();
    }

    public virtual void DestroySelf()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        GameEvents.OnFreezeObstacles -= Freeze;
        GameEvents.OnUnfreezeObstacles -= Unfreeze;
        GameEvents.OnGameOver -= OnGameOver;
        GameEvents.OnRestart -= DestroySelf;

        if (obstaclePool != null && poolPrefab != null)
        {
            obstaclePool.Return(gameObject, poolPrefab);
        }
        else
        {
            // Fallback for obstacles that aren't being pooled
            Destroy(gameObject);
        }
    }

    protected virtual void OnFrozen()
    {
    }

    protected virtual void OnUnfrozen()
    {
    }
}