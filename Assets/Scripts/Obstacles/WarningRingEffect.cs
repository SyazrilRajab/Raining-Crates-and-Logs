using UnityEngine;

public class WarningRingEffect : MonoBehaviour
{
    private float targetScale;
    private float duration;

    private float timer;
    private bool paused;

    public void Initialize(float explosionRadius, float fuseTime)
    {
        targetScale = explosionRadius * 2f;
        duration = fuseTime;

        timer = 0f;
        transform.localScale = Vector3.zero;
    }

    private void OnEnable()
    {
        GameEvents.OnFreezeObstacles += Pause;
        GameEvents.OnUnfreezeObstacles += Resume;
    }

    private void OnDisable()
    {
        GameEvents.OnFreezeObstacles -= Pause;
        GameEvents.OnUnfreezeObstacles -= Resume;
    }

    private void Pause()
    {
        paused = true;
    }

    private void Resume()
    {
        paused = false;
    }

    void Update()
    {
        if (paused)
            return;

        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / duration);

        transform.localScale =Vector3.one * Mathf.Lerp(0f, targetScale, t);
    }
}