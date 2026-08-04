using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleSpawnData", menuName = "Game/Collectible Spawn Data")]
public class CollectibleSpawnData : ScriptableObject
{
    public GameObject collectiblePrefab;

    [Range(0f, 1f)]
    public float spawnWeight = 1f;
    public int maximumWave = 999;
    public int minimumWave = 1;
}