using System.Collections.Generic;
using UnityEngine;

public class StatManagerComponent : BaseBehaviour
{
    const float MAXIMUM_SPEED_POSSIBLE = 12f;
    [SerializeField] private Dictionary<AffectedStat, Stat> stats;

    public float GetStatValue(AffectedStat affectedStat)
    {

        if (!stats.TryGetValue(affectedStat, out Stat stat))
        {
            Log.Warning(this, $"Missing stat data or invaild key '{affectedStat}' ");
        }

        return CalculateStat(stat, affectedStat, stat.MaximumValue);
    }

    private float CalculateStat(Stat stat, AffectedStat affectedStat, float maximum = float.MaxValue, float minimum = 0)
    {

        if (Entity.EffectManager == null)
            return Mathf.Clamp(stat.BaseValue, minimum, maximum);

        float flat = 0;
        float modifier = 1f;
        float cap = maximum;
        float set = 0;

        int currentPriority = int.MinValue;
        bool hasSetModifierType = false;

        for (int i = Entity.EffectManager.OrderedEffects.Count - 1; i >= 0; i--)
        {
            Effect effect = Entity.EffectManager.OrderedEffects[i];

            if (effect.AffectedStat != affectedStat)
                continue;

            switch (effect.ModifierType)
            {
                case ModifierType.FlatAddition:
                    flat += effect.Value;
                    break;

                case ModifierType.Multiplier:
                    modifier *= effect.Value;
                    break;

                case ModifierType.Cap:
                    cap = Mathf.Min(cap, effect.Value);
                    break;

                case ModifierType.Set:
                    if (currentPriority > effect.EffectPriority)
                        continue;

                    hasSetModifierType = true;
                    set = effect.Value;
                    currentPriority = effect.EffectPriority;
                    break;
            }
        }

        float result = hasSetModifierType ? set : (stat.BaseValue * modifier) + flat;

        return Mathf.Clamp(result, minimum, cap);

    }

}