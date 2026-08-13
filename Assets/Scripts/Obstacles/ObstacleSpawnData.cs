using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleSpawnData", menuName = "Game/Obstacle Spawn Data")]
public class ObstacleSpawnData : ScriptableObject
{
    public GameObject obstaclePrefab;

    [Range(0f, 1f)]
    public float spawnWeight = 1f;
    public int maximumWave = 999;
    public int minimumWave = 1;

    [Min(0)]
    public int initialPoolSize = 5;
}