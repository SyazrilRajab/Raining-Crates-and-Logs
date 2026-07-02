using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private float xRangeMin = 0f;
    [SerializeField] private float xRangeMax = 20f;
    [SerializeField] private float minSpacing = 2f;
    [SerializeField] private float obstacleSpawnRate = 1f;
    [SerializeField] private float spawnOffset = 2f;

    public List<GameObject> obstacles;
    private Coroutine spawnCoroutine;
    private Coroutine collectibleCoroutine;
    private float lastSpawnX;
    private bool obstaclesFrozen;

    public List<GameObject> collectibles;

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
    }

    void OnDisable()
    {
        GameEvents.OnGameStartWithDifficulty -= StartSpawning;
        GameEvents.OnGameOver -= StopSpawning;
        GameEvents.OnRestart -= StopSpawning;
        GameEvents.OnRestart -= ResetSpawning;
        GameEvents.OnFreezeObstacles -= FreezeSpawning;
        GameEvents.OnUnfreezeObstacles -= UnfreezeSpawning;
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
        if (obstacles.Count == 0) return;
        int index = Random.Range(0, obstacles.Count);
        float x;
        int tries = 0;

        do
        {
            x = Random.Range(xRangeMin, xRangeMax);
            tries++;
        }
        while (Mathf.Abs(x - lastSpawnX) < minSpacing && tries < 10);

        lastSpawnX = x;

        float spawnY =CameraManager.Instance.GetTopWorldY() + spawnOffset;

        Vector3 spawnPos =new Vector3(x,spawnY,0f);
        GameObject prefab = obstacles[index];

        Instantiate(prefab,spawnPos,prefab.transform.rotation);
    }

    void SpawnCollectible()
    {
        if (collectibles.Count == 0) return;
        int index = Random.Range(0, collectibles.Count);

        float x = Random.Range(xRangeMin, xRangeMax);

        float spawnY = CameraManager.Instance.GetTopWorldY() + spawnOffset;

        Vector3 spawnPos = new Vector3(x, spawnY, 0f);

        GameObject prefab = collectibles[index];

        Instantiate(prefab,spawnPos,prefab.transform.rotation);
    }
    public void SetObstacleSpawnRate(float newRate)
    {
        obstacleSpawnRate = newRate;
    }
}