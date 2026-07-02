using UnityEngine;

public class WarningRingEffect : MonoBehaviour
{
    private float targetScale;
    private float duration;

    private float timer;

    public void Initialize(float explosionRadius,float fuseTime)
    {
        targetScale = explosionRadius * 2f;
        duration = fuseTime;

        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float t =Mathf.Clamp01(timer / duration);

        transform.localScale =Vector3.one *Mathf.Lerp(0f,targetScale,t);
    }
}