using System.Collections.Generic;
using UnityEngine;

public class ObstaclePool : MonoBehaviour
{
    [SerializeField] private List<ObstacleSpawnData> obstaclePool;
    private HashSet<GameObject> activeObstacles = new();
    private Dictionary<GameObject, Queue<GameObject>> pools = new();

    void Awake()
    {
        foreach (ObstacleSpawnData data in obstaclePool)
        {
            if (data.obstaclePrefab == null)
                continue;

            Queue<GameObject> pool = new();
            pools[data.obstaclePrefab] = pool;

            // Pre-create inactive obstacles
            for (int i = 0; i < data.initialPoolSize; i++)
            {
                GameObject obstacle = Instantiate(data.obstaclePrefab);

                obstacle.SetActive(false);

                pool.Enqueue(obstacle);
            }
        }
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            Debug.LogWarning($"No pool exists for {prefab.name}.");
            return null;
        }

        GameObject obstacle;

        if (pools[prefab].Count > 0)
        {
            obstacle = pools[prefab].Dequeue();
        }
        else
        {
            // Pool has run out, so create another one
            obstacle = Instantiate(prefab);
        }

        ObstacleBase obstacleBase = obstacle.GetComponent<ObstacleBase>();

        if (obstacleBase != null)
        {
            obstacleBase.SetPool(this, prefab);

            Rigidbody rb = obstacleBase.Rigidbody;

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = false;
                rb.Sleep();
            }
        }

        obstacle.transform.SetPositionAndRotation(position, rotation);
        obstacle.SetActive(true);
        activeObstacles.Add(obstacle);
        return obstacle;
    }

    public void Return(GameObject obstacle, GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            Debug.LogWarning($"No pool exists for {prefab.name}.");
            Destroy(obstacle);
            return;
        }

        obstacle.SetActive(false);
        activeObstacles.Remove(obstacle);
        pools[prefab].Enqueue(obstacle);
    }
    public void ReturnAll()
    {
        List<GameObject> activeList = new(activeObstacles);

        foreach (GameObject obstacle in activeList)
        {
            if (obstacle.TryGetComponent<ObstacleBase>(out ObstacleBase obstacleBase))
            {
                obstacleBase.DestroySelf();
            }
        }
    }
}