using System.Collections;
using UnityEngine;

public class ExplosiveObstacle : ObstacleBase
{
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private int explosionDamage = 1;
    [SerializeField] private GameObject warningRing;
    [SerializeField] private float fuseTime = 2.5f;
    [SerializeField] private float triggerRadius = 2f;
    [SerializeField] private ParticleSystem explosionParticle;
    [SerializeField] private LayerMask playerLayer;

    private bool isDetonating;
    private Coroutine fuseRoutine;
    private GameObject warningInstance;
    private void Update()
    {
        if (isFrozen)
            return;

        if (isDetonating) 
            return;

        Collider[] hits = Physics.OverlapSphere(transform.position, triggerRadius, playerLayer);

        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent(out PlayerController player))
                continue;

            if (player.IsDashing)
            {
                ExplodeInstant();
                return;
            }

            BeginDetonation();
            return;
        }
    }

    //Interactions//
    protected override void OnHitGround()
    {
        BeginDetonation();
    }
    protected override void OnHitPlayer(PlayerController player)
    {
        for (int i = 0; i < explosionDamage; i++)
        {
            player.TakeDamage();
        }
        ExplodeInstant();
    }

    //Explosion Flow//
    private void BeginDetonation()
    {
        if (isDetonating)
            return;

        isDetonating = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (col != null)
        {
            col.enabled = false;
        }

        if (warningRing != null)
        {
            warningInstance = Instantiate(warningRing,transform.position,Quaternion.identity);

            if (warningInstance.TryGetComponent(out WarningRingEffect ring))
            {
                ring.Initialize(explosionRadius, fuseTime);
            }
        }

        fuseRoutine = StartCoroutine(Fuse());
    }
    private IEnumerator Fuse()
    {
        yield return new WaitForSeconds(fuseTime);
        Explode();
    }
    private void Explode()
    {
        if (warningInstance != null)
            Destroy(warningInstance);

        if (explosionParticle != null)
            Instantiate(explosionParticle,transform.position,Quaternion.identity);

        GameEvents.OnExplosion?.Invoke();

        ApplyDamage();

        DestroySelf();
    }
    private void ExplodeInstant()
    {
        if (warningInstance != null)
            Destroy(warningInstance);

        if (fuseRoutine != null)
            StopCoroutine(fuseRoutine);

        if (explosionParticle != null)
            Instantiate(explosionParticle,transform.position,Quaternion.identity);

        DestroySelf();
    }
    private void ApplyDamage()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,explosionRadius,playerLayer);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out PlayerController player))
            {
                for (int i = 0; i < explosionDamage; i++)
                {
                    player.TakeDamage();
                }
            }
        }
    }
    protected override void OnFrozen()
    {
        if (fuseRoutine != null)
        {
            StopCoroutine(fuseRoutine);
            fuseRoutine = null;
        }
    }
    protected override void OnUnfrozen()
    {
        if (isDetonating && fuseRoutine == null)
        {
            fuseRoutine = StartCoroutine(Fuse());
        }
    }
    public override void DestroySelf()
    {
        if (warningInstance != null)
        {
            Destroy(warningInstance);
        }

        if (fuseRoutine != null)
        {
            StopCoroutine(fuseRoutine);
            fuseRoutine = null;
        }

        base.DestroySelf();
    }
}