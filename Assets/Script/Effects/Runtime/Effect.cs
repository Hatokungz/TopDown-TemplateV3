using System;
using UnityEngine;

[System.Serializable]
public class Effect
{
    const float INFINITE_DURATION = -1;
    static private int idCounter;
    private float elapsedTime;

    public string DefinitionId { get; private set; }
    public int Id { get; private set; }
    public EffectType EffectType { get; private set; }
    public AffectedStat AffectedStat { get; private set; }
    public ModifierType ModifierType { get; private set; }
    public float Value { get; private set; }
    public float Duration { get; private set; }
    public int EffectPriority { get; private set; }
    public float RemainDuration => Mathf.Max(0, Duration - elapsedTime);
    public bool IsExpired => Duration > 0 && elapsedTime >= Duration;
    public bool IsInfinity => Duration == INFINITE_DURATION;

    internal Effect(
        string definitionId,
        EffectType effectType,
        AffectedStat affectedStat,
        ModifierType modifierType,
        float value,
        float duration,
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
        EffectPriority = effectPriority;
    }

    public bool Tick(float deltaTime)
    {
        if (deltaTime <= 0 || IsInfinity)
            return false;

        elapsedTime += deltaTime;
        return IsExpired;
    }

    public void RefreshDuration()
    {
        elapsedTime = 0;
    }

}