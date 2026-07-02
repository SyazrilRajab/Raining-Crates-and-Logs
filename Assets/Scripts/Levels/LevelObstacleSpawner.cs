using System.Collections.Generic;
using UnityEngine;

public class LevelObstacleSpawner : MonoBehaviour
{
    private GameObject currentLayout;
    private int currentTier = -1;

    [Header("Layout Pools")]
    [SerializeField] private List<GameObject> easyLayouts;
    [SerializeField] private List<GameObject> mediumLayouts;
    [SerializeField] private List<GameObject> hardLayouts;

    [Header("Scene References")]
    [SerializeField] private Transform layoutHolder;

    void OnEnable()
    {
        GameEvents.OnWaveChanged += SpawnLayout;
        GameEvents.OnRestart += ResetLayouts;
    }

    void OnDisable()
    {
        GameEvents.OnWaveChanged -= SpawnLayout;
        GameEvents.OnRestart -= ResetLayouts;
    }
    private void SpawnLayout(int wave)
    {
        int tier;

        if (wave < 5)
            tier = 0;
        else if (wave <= 20)
            tier = 1;
        else if (wave <= 40)
            tier = 2;
        else
            tier = 3;

        if (tier == currentTier)
            return;

        currentTier = tier;

        if (currentLayout != null)
        {
            Destroy(currentLayout);
            Debug.Log(currentLayout.name);
        }
        else
        {
            Debug.Log("No layout this tier.");
        }

        if (tier == 1)
        {
            int index = Random.Range(0, easyLayouts.Count);

            currentLayout = Instantiate(easyLayouts[index],layoutHolder);
        }
        if (tier == 2)
        {
            int index = Random.Range(0, mediumLayouts.Count);

            currentLayout = Instantiate(mediumLayouts[index],layoutHolder);
        }

        if (tier == 3)
        {
            int index = Random.Range(0, hardLayouts.Count);

            currentLayout = Instantiate(hardLayouts[index],layoutHolder);
        }

        Debug.Log("Layout tier changed.");
    }
    private void ResetLayouts()
    {
        currentTier = -1;

        if (currentLayout != null)
        {
            Destroy(currentLayout);
            currentLayout = null;
        }
    }
}