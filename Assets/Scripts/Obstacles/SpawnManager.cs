using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private float obstacleMinSpacing = 2f;
    [SerializeField] private float collectibleMinSpacing = 1f;
    [SerializeField] private float obstacleSpawnRate = 1f;
    [SerializeField] private float spawnOffset = 2f;
    [SerializeField] private List<ObstacleSpawnData> obstaclePool;
    [SerializeField] private List<CollectibleSpawnData> collectiblePool;
    private int currentWave = 1;
    private Coroutine spawnCoroutine;
    private Coroutine collectibleCoroutine;
    private float lastObstacleSpawnX;
    private float lastCollectibleSpawnX;
    private bool obstaclesFrozen;

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStartWithDifficulty += StartSpawning;
        GameEvents.OnGameOver += StopSpawning;
        GameEvents.OnRestart += StopSpawning;
        GameEvents.OnRestart += ResetSpawning;
        GameEvents.OnFreezeObstacles += FreezeSpawning;
        GameEvents.OnUnfreezeObstacles += UnfreezeSpawning;
        GameEvents.OnWaveChanged += UpdateCurrentWave;
    }

    void OnDisable()
    {
        GameEvents.OnGameStartWithDifficulty -= StartSpawning;
        GameEvents.OnGameOver -= StopSpawning;
        GameEvents.OnRestart -= StopSpawning;
        GameEvents.OnRestart -= ResetSpawning;
        GameEvents.OnFreezeObstacles -= FreezeSpawning;
        GameEvents.OnUnfreezeObstacles -= UnfreezeSpawning;
        GameEvents.OnWaveChanged -= UpdateCurrentWave;
    }

    void StartSpawning(int difficulty)
    {
        StopSpawning();

        spawnCoroutine = StartCoroutine(ObstacleRoutine());

        collectibleCoroutine = StartCoroutine(CollectibleRoutine());
    }

    void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        if (collectibleCoroutine != null)
        {
            StopCoroutine(collectibleCoroutine);
            collectibleCoroutine = null;
        }
    }
    IEnumerator ObstacleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(obstacleSpawnRate);

            if (!obstaclesFrozen)
            {
                SpawnObstacle();
            }
        }
    }
    IEnumerator CollectibleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3f, 6f));

            if (!obstaclesFrozen)
            {
                SpawnCollectible();
            }
        }
    }

    void ResetSpawning()
    {
        obstaclesFrozen = false;

        StopSpawning();

        // Destroy all remaining obstacles
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obj in objs)
        {
            Destroy(obj);
        }
        GameObject[] collectibleObjects = GameObject.FindGameObjectsWithTag("Collectible");

        foreach (GameObject obj in collectibleObjects)
        {
            Destroy(obj);
        }
    }
    void FreezeSpawning()
    {
        obstaclesFrozen = true;
    }

    void UnfreezeSpawning()
    {
        obstaclesFrozen = false;
    }

    void SpawnObstacle()
    {
        // Build a list of obstacles that are unlocked for the current wave
        List<ObstacleSpawnData> availableObstacles = new();

        foreach (ObstacleSpawnData obstacle in obstaclePool)
        {
            if (currentWave >= obstacle.minimumWave && currentWave <= obstacle.maximumWave)
            {
                availableObstacles.Add(obstacle);
            }
        }

        if (availableObstacles.Count == 0)
            return;

        ObstacleSpawnData selectedObstacle = GetWeightedObstacle(availableObstacles);

        float x;
        int tries = 0;

        do
        {
            x = Random.Range(CameraManager.Instance.LeftBoundary,CameraManager.Instance.RightBoundary);

            tries++;
        }
        while (Mathf.Abs(x - lastObstacleSpawnX) < obstacleMinSpacing && tries < 10);

        lastObstacleSpawnX = x;

        float spawnY = CameraManager.Instance.TopBoundary + spawnOffset;
        Vector3 spawnPos = new Vector3(x, spawnY, 0f);

        GameObject prefab = selectedObstacle.obstaclePrefab;

        Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }
    private ObstacleSpawnData GetWeightedObstacle(List<ObstacleSpawnData> pool)
    {
        float totalWeight = 0f;

        foreach (ObstacleSpawnData data in pool)
        {
            totalWeight += data.spawnWeight;
        }

        float randomPoint = Random.Range(0f, totalWeight);

        foreach (ObstacleSpawnData data in pool)
        {
            if (randomPoint < data.spawnWeight)
                return data;

            randomPoint -= data.spawnWeight;
        }

        return pool[pool.Count - 1];
    }
    public void SetObstacleSpawnRate(float newRate)
    {
        obstacleSpawnRate = newRate;
    }
    void SpawnCollectible()
    {
        // Build a list of collectibles that are unlocked for the current wave
        List<CollectibleSpawnData> availableCollectibles = new();

        foreach (CollectibleSpawnData collectible in collectiblePool)
        {
            if (currentWave >= collectible.minimumWave && currentWave <= collectible.maximumWave)
            {
                availableCollectibles.Add(collectible);
            }
        }

        if (availableCollectibles.Count == 0)
            return;

        CollectibleSpawnData selectedCollectible = GetWeightedCollectible(availableCollectibles);

        float x;
        int tries = 0;

        do
        {
            x = Random.Range(CameraManager.Instance.LeftBoundary, CameraManager.Instance.RightBoundary);

            tries++;
        }
        while (Mathf.Abs(x - lastCollectibleSpawnX) < collectibleMinSpacing && tries < 10);

        lastCollectibleSpawnX = x;

        float spawnY = CameraManager.Instance.TopBoundary + spawnOffset;
        Vector3 spawnPos = new Vector3(x, spawnY, 0f);

        GameObject prefab = selectedCollectible.collectiblePrefab;

        Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }
    private CollectibleSpawnData GetWeightedCollectible(List<CollectibleSpawnData> pool)
    {
        float totalWeight = 0f;

        foreach (CollectibleSpawnData data in pool)
        {
            totalWeight += data.spawnWeight;
        }

        float randomPoint = Random.Range(0f, totalWeight);

        foreach (CollectibleSpawnData data in pool)
        {
            if (randomPoint < data.spawnWeight)
                return data;

            randomPoint -= data.spawnWeight;
        }

        return pool[pool.Count - 1];
    }
    void UpdateCurrentWave(int wave)
    {
        currentWave = wave;
    }
}