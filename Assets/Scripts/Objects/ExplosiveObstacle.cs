using System.Collections;
using UnityEngine;

/// <summary>
/// Explodes when it hits the ground or after player proximity.
/// Shows warning ring before detonation.
/// </summary>
public class ExplosiveObstacle : MonoBehaviour
{
    // ========================
    // Settings
    // ========================

    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private int explosionDamage = 1;

    [SerializeField] private GameObject warningRing;
    [SerializeField] private float fuseTime = 0.75f;

    [SerializeField] private float triggerRadius = 2f;

    [SerializeField] private ParticleSystem explosionParticle;

    [SerializeField] private LayerMask playerLayer;

    // ========================
    // Components
    // ========================

    private Rigidbody obstacleRb;
    private Coroutine detonationCoroutine;
    private Collider obstacleCollider;
    private GameObject activeWarningRing;

    // ========================
    // State
    // ========================

    private bool hasCollided;
    private bool hasExploded;
    private bool isDetonating;
    private bool isFrozen;

    void Awake()
    {
        obstacleRb = GetComponent<Rigidbody>();
        obstacleCollider = GetComponent<Collider>();
    }

    void OnEnable()
    {
        GameEvents.OnGameOver += OnGameOver;
        GameEvents.OnFreezeObstacles += Freeze;
        GameEvents.OnUnfreezeObstacles += Unfreeze;

        hasCollided = false;
        hasExploded = false;
        isDetonating = false;

        if (obstacleCollider != null)
            obstacleCollider.enabled = true;
    }

    void OnDisable()
    {
        GameEvents.OnGameOver -= OnGameOver;
        GameEvents.OnFreezeObstacles -= Freeze;
        GameEvents.OnUnfreezeObstacles -= Unfreeze;
    }

    void Update()
    {
        if (isFrozen)
        {
            return;
        }

        if (hasExploded || isDetonating)
            return;

        Collider[] hits = Physics.OverlapSphere(transform.position,triggerRadius,playerLayer);

        foreach (Collider hit in hits)
        {
            if (!hit.TryGetComponent(out PlayerController player))
                continue;

            if (player.IsDashing)
            {
                ExplodeInstantly();
                return;
            }

            StartDetonation();
            return;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasCollided || hasExploded)
            return;

        hasCollided = true;

        if (obstacleCollider != null)
            obstacleCollider.enabled = false;

        if (collision.gameObject.CompareTag("Ground"))
        {
            StartDetonation();
        }
        else if (collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.TakeDamage();
            ExplodeInstantly();
        }
    }
    private void Freeze()
    {
        isFrozen = true;

        if (detonationCoroutine != null)
        {
            StopCoroutine(detonationCoroutine);
            detonationCoroutine = null;
        }

        // Only freeze barrels that are still falling.
        if (!isDetonating && obstacleRb != null)
        {
            obstacleRb.isKinematic = true;
        }
    }
    private void Unfreeze()
    {
        isFrozen = false;

        // Resume falling only if the barrel wasn't already stopped for its own detonation.
        if (!isDetonating && obstacleRb != null)
        {
            obstacleRb.isKinematic = false;
        }

        // Resume the fuse timer if it was paused.
        if (isDetonating && !hasExploded)
        {
            detonationCoroutine = StartCoroutine(DetonationRoutine());
        }
    }
    private void OnGameOver()
    {
        Freeze();
    }

    // ========================
    // Detonation Flow
    // ========================

    private void StartDetonation()
    {
        if (isDetonating || hasExploded)
            return;

        isDetonating = true;


        if (obstacleRb != null)
        {
            obstacleRb.linearVelocity = Vector3.zero;
            obstacleRb.isKinematic = true;
        }

        if (obstacleCollider != null)
        {
            obstacleCollider.enabled = false;
        }

        if (warningRing != null)
        {
            activeWarningRing = Instantiate(warningRing,transform.position,Quaternion.identity);
            WarningRingEffect ring = activeWarningRing.GetComponent<WarningRingEffect>();

            if (ring != null)
            {
                ring.Initialize(explosionRadius,fuseTime);
            }

            activeWarningRing.SetActive(true);
        }

        detonationCoroutine = StartCoroutine(DetonationRoutine());
    }

    private IEnumerator DetonationRoutine()
    {
        yield return new WaitForSeconds(fuseTime);
        Explode();
    }

    // ========================
    // Explosion
    // ========================

    private void Explode()
    {

        if (hasExploded)
            return;

        hasExploded = true;
        isDetonating = false;
        isFrozen = false;

        if (activeWarningRing != null)
            Destroy(activeWarningRing);

        if (explosionParticle != null)
            Instantiate(explosionParticle, transform.position, Quaternion.identity);

        ApplyExplosionDamage();

        Destroy(gameObject);
    }

    private void ExplodeInstantly()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        if (activeWarningRing != null)
            Destroy(activeWarningRing);

        if (explosionParticle != null)
            Instantiate(explosionParticle, transform.position, Quaternion.identity);

        if (detonationCoroutine != null)
        {
            StopCoroutine(detonationCoroutine);
        }
        Destroy(gameObject);
    }

    private void ApplyExplosionDamage()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,explosionRadius,playerLayer);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out PlayerController player))
            {
                for (int i = 0; i < explosionDamage; i++)
                    player.TakeDamage();
            }
        }
    }

    // ========================
    // Debug
    // ========================

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}