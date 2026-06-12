using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    public int scoreValue = 5;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            ICollectibleEffect effect = GetComponent<ICollectibleEffect>();

            if (effect != null)
            {
                effect.Apply(player);
            }
            else
            {
                GameEvents.OnScoreAdd?.Invoke(scoreValue);
            }

            Destroy(gameObject);
        }
    }
}