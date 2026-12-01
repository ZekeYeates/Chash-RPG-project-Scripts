using System.Collections.Generic;
public static class TypeChart
{
    static Dictionary<MonsterType, Dictionary<MonsterType, float>> chart
     = new Dictionary <MonsterType, Dictionary <MonsterType, float>>()
    {
        {MonsterType.Holy, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Dark, 2.0f},
                {MonsterType.Holy, 0.5f}
            }
        },
        {MonsterType.Dark, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Holy, 0.5f},
                {MonsterType.Dark, 0.5f}
            }
        },
        {MonsterType.Fire, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Grass, 2.0f},
                {MonsterType.Fire, 0.5f},
                {MonsterType.Water, 0.5f}
            }
        },
        {MonsterType.Water, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Fire, 2.0f},
                {MonsterType.Grass, 0.5f},
                {MonsterType.Water, 0.5f}
            }
        },
        {MonsterType.Grass, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Water, 2.0f},
                {MonsterType.Fire, 0.5f},
                {MonsterType.Grass, 0.5f}
            }
        },
        {MonsterType.Poison, new Dictionary<MonsterType, float>()
            {
                {MonsterType.Grass, 2.0f},
                {MonsterType.Holy, 0.5f}
            }
        }
    };
    public static float GetMultiplier(MonsterType attackType, MonsterType defType1, MonsterType defType2)
    {
        float multiplier = 1.0f;
        if (chart.ContainsKey(attackType))
        {
            if(chart[attackType].ContainsKey(defType1))
                multiplier *= chart[attackType][defType1];
            if(defType2 != MonsterType.None && chart[attackType].ContainsKey(defType2))
                multiplier *= chart[attackType][defType2];
        }
        return multiplier;
    }
}