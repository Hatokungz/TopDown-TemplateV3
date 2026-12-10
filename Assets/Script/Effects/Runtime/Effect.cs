using System;
using UnityEngine;

[System.Serializable]
public class Effect
{
    const float INFINITE_DURATION = 0;
    static private int idCounter;
    private float elapsedTime;

    public string DefinitionId { get; private set; }
    public int Id { get; private set; }
    public EffectType EffectType { get; private set; }
    public AffectedStat AffectedStat { get; private set; }
    public ModifierType ModifierType { get; private set; }
    public float Value { get; private set; }
    public float Duration { get; private set; }
    public int Stack { get; private set; }
    public int EffectPriority { get; private set; }
    public bool IsExpired => Duration > 0 && elapsedTime >= Duration;
    public bool IsInfinity => Duration == INFINITE_DURATION;

    internal Effect(
        string definitionId,
        EffectType effectType,
        AffectedStat affectedStat,
        ModifierType modifierType,
        float value,
        float duration,
        int stack,
        int effectPriority
    )
    {
        DefinitionId = definitionId;
        Id = ++idCounter;
        EffectType = effectType;
        AffectedStat = affectedStat;
        ModifierType = modifierType;
        Value = value;
        Duration = duration;
        Stack = stack;
        EffectPriority = effectPriority;
    }

    internal Effect(EffectDefinition data)
    {
        DefinitionId = data.definitionId;
        Id = ++idCounter;
        EffectType = data.effectType;
        AffectedStat = data.affectedStat;
        ModifierType = data.modifierType;
        Value = data.value;
        Duration = data.duration;
        Stack = data.stack;
        EffectPriority = data.effectPriority;
    }

    internal bool TryTick(float deltaTime)
    {
        if (deltaTime >= 0 && !IsInfinity && !IsExpired)
        {
            elapsedTime += deltaTime;
        }

        return !IsExpired;
    }

    internal void RefreshDuration()
    {
        elapsedTime = 0;
    }

}