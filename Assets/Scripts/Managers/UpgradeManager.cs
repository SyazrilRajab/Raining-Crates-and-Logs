using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField]
    private List<UpgradeData> allUpgrades = new List<UpgradeData>();

    public static UpgradeManager Instance;

    private void Awake()
    {
        Instance = this;
    }
    public List<UpgradeData> GetUpgradeChoices(int amount)
    {
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);

        List<UpgradeData> choices = new List<UpgradeData>();

        amount = Mathf.Min(amount, pool.Count);

        for (int i = 0; i < amount; i++)
        {
            int index = Random.Range(0, pool.Count);

            choices.Add(pool[index]);

            pool.RemoveAt(index);
        }

        return choices;
    }
}