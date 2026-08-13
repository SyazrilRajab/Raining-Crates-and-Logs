using System.Collections.Generic;
using UnityEngine;

public static class WeightedRandom
{
    public static T Choose<T>(List<T> items, System.Func<T, float> weightGetter)
    {
        float totalWeight = 0f;

        foreach (T item in items)
        {
            totalWeight += weightGetter(item);
        }

        float randomPoint = Random.Range(0f, totalWeight);

        foreach (T item in items)
        {
            if (randomPoint < weightGetter(item))
            {
                return item;
            }

            randomPoint -= weightGetter(item);
        }

        return items[^1];
    }
}