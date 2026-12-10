using System;

[Serializable]
public struct EffectDefinition
{
    public string definitionId;
    public EffectType effectType;
    public AffectedStat affectedStat;
    public ModifierType modifierType;
    public float value;
    public float duration;
    public int stack;
    public int effectPriority;
}
