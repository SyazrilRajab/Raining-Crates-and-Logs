using UnityEngine;

/// <summary>
/// Controls wave progression and difficulty scaling.
/// Increases obstacle spawn intensity over time.
/// </summary>
public class WaveManager : MonoBehaviour
{
    [SerializeField] private float baseWaveDuration = 20f;

    private float waveTimer;

    private int currentWave;

    private SpawnManager spawnManager;

    // Prevents wave updates after game over
    private bool waveActive = false;

    void Start()
    {
        // Cache SpawnManager reference once at startup
        spawnManager = FindFirstObjectByType<SpawnManager>();
    }

    // ========================
    // Event Subscriptions
    // ========================

    void OnEnable()
    {
        GameEvents.OnGameStart += StartWaveSystem;
        GameEvents.OnGameOver += StopWaveSystem;
        GameEvents.OnRestart += ResetWaves;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= StartWaveSystem;
        GameEvents.OnGameOver -= StopWaveSystem;
        GameEvents.OnRestart -= ResetWaves;
    }

    void Update()
    {
        if (!waveActive) return;

        waveTimer -= Time.deltaTime;

        // Advance to next wave once timer expires
        if (waveTimer <= 0f)
        {
            NextWave();
        }
    }

    void StartWaveSystem()
    {
        currentWave = 1;

        BeginWave();
    }

    void BeginWave()
    {
        waveActive = true;

        waveTimer = baseWaveDuration;

        float spawnRate =
            Mathf.Max(0.25f, 1.5f - currentWave * 0.1f);

        spawnManager.SetObstacleSpawnRate(spawnRate);
        GameEvents.OnWaveChanged?.Invoke(currentWave);
        Debug.Log("Wave " + currentWave);
        Debug.Log("Spawn Rate: " + spawnRate);
    }

    void NextWave()
    {
        currentWave++;

        BeginWave();
    }

    void StopWaveSystem()
    {
        waveActive = false;
    }

    void ResetWaves()
    {
        currentWave = 0;

        waveTimer = 0f;

        waveActive = false;
    }
}