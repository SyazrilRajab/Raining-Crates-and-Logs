using UnityEngine;

[CreateAssetMenu(fileName = "SpawnPatternData", menuName = "Game/Spawn Pattern Data")]
public class SpawnPatternData : ScriptableObject
{
    public string patternName;

    [Range(0f, 1f)]
    public float spawnWeight = 1f;

    public int minimumWave = 1;
    public int maximumWave = 999;

    public int obstacleCount = 1;

    public Vector2[] offsets;
}