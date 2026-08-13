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
    [SerializeField] private ObstaclePool obstaclePoolManager;
    [SerializeField] private float patternSpacing = 2f;
    [SerializeField] private float formationHorizontalSpacing = 2f;
    [SerializeField] private float formationVerticalSpacing = 2f;
    private int currentWave = 1;
    private Coroutine spawnCoroutine;
    private Coroutine collectibleCoroutine;
    private float lastObstacleSpawnX;
    private float lastCollectibleSpawnX;
    private bool spawningFrozen;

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

            if (!spawningFrozen)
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

            if (!spawningFrozen)
            {
                SpawnCollectible();
            }
        }
    }

    void ResetSpawning()
    {
        spawningFrozen = false;
        StopSpawning();
        obstaclePoolManager.ReturnAll();
        GameObject[] collectibleObjects = GameObject.FindGameObjectsWithTag("Collectible");
        foreach (GameObject obj in collectibleObjects)
        {
            Destroy(obj);
        }
    }
    void FreezeSpawning()
    {
        spawningFrozen = true;
    }

    void UnfreezeSpawning()
    {
        spawningFrozen = false;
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

        ObstacleSpawnData selectedObstacle = WeightedRandom.Choose(availableObstacles,obstacle => obstacle.spawnWeight);

        GameObject prefab = selectedObstacle.obstaclePrefab;

        float centerX = GetSpawnX(lastObstacleSpawnX, obstacleMinSpacing);
        lastObstacleSpawnX = centerX;

        float spawnY = CameraManager.Instance.TopBoundary + spawnOffset;

        // Pick one of five formation types
        int pattern = Random.Range(0, 5);

        switch (pattern)
        {
            // -----------------------------
            // Pattern 0
            // Single obstacle
            // -----------------------------
            case 0:
                {
                    obstaclePoolManager.Get(prefab,new Vector3(centerX, spawnY, 0f),prefab.transform.rotation);
                    break;
                }

            // -----------------------------
            // Pattern 1
            // Vertical line
            // O
            // O
            // O
            // -----------------------------
            case 1:
                {
                    for (int i = 0; i < 3; i++)
                    {
                        obstaclePoolManager.Get(prefab, new Vector3(centerX, spawnY + i * formationVerticalSpacing, 0f),prefab.transform.rotation);
                    }
                    break;
                }

            // -----------------------------
            // Pattern 2
            // Horizontal line
            // O O O
            // -----------------------------
            case 2:
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        obstaclePoolManager.Get(prefab, new Vector3(centerX + i * formationHorizontalSpacing, spawnY, 0f),prefab.transform.rotation);
                    }
                    break;
                }

            // -----------------------------
            // Pattern 3
            // Diagonal ↘
            // O
            //   O
            //     O
            // -----------------------------
            case 3:
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float x = centerX + (i - 1) * formationHorizontalSpacing;
                        float y = spawnY + (2 - i) * formationVerticalSpacing;

                        obstaclePoolManager.Get(prefab, new Vector3(x, y, 0f),prefab.transform.rotation);
                    }
                    break;
                }

            // -----------------------------
            // Pattern 4
            // Diagonal ↙
            //     O
            //   O
            // O
            // -----------------------------
            case 4:
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float x = centerX - (i - 1) * formationHorizontalSpacing;
                        float y = spawnY + (2 - i) * formationVerticalSpacing;

                        obstaclePoolManager.Get(prefab, new Vector3(x, y, 0f),prefab.transform.rotation);
                    }
                    break;
                }
        }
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

        CollectibleSpawnData selectedCollectible = WeightedRandom.Choose(availableCollectibles,collectible => collectible.spawnWeight);

        float x = GetSpawnX(lastCollectibleSpawnX, collectibleMinSpacing);
        lastCollectibleSpawnX = x;

        float spawnY = CameraManager.Instance.TopBoundary + spawnOffset;
        Vector3 spawnPos = new Vector3(x, spawnY, 0f);

        GameObject prefab = selectedCollectible.collectiblePrefab;

        Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }
    private float GetSpawnX(float lastSpawnX, float minSpacing)
    {
        float x;
        int tries = 0;

        do
        {
            x = Random.Range(CameraManager.Instance.LeftBoundary,CameraManager.Instance.RightBoundary);

            tries++;
        }
        while (Mathf.Abs(x - lastSpawnX) < minSpacing && tries < 10);

        return x;
    }
    void UpdateCurrentWave(int wave)
    {
        currentWave = wave;
    }
}