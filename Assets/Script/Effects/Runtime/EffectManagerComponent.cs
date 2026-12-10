using System;
using System.Collections.Generic;
using UnityEngine;

public class EffectManagerComponent : BaseBehaviour
{
    [Header("References")]
    [SerializeField] private EffectDataBase effectDataBase;

    private readonly Dictionary<int, Effect> activeEffects = new();
    private readonly List<Effect> orderedEffects = new();
    private readonly List<int> expiredEffects = new();
    private int previousEffectCount = 0;

    public IReadOnlyDictionary<int, Effect> ActiveEffects => activeEffects;
    public IReadOnlyList<Effect> OrderedEffects => orderedEffects;
    public event Action OnEffectChanges;

    private void Start()
    {
        effectDataBase = EffectDataBase.Instance;
        if (effectDataBase == null)
        {
            Log.Error(this, $"{nameof(EffectDataBase)} is not presented.");
        }
    }

    private void Update()
    {
        ProcessEffectDuration();
    }
    private void LateUpdate()
    {
        TriggerEventEffectChanges();
    }

    public void ApplyEffect(string definitionId)
    {
        if (effectDataBase == null)
            return;

        if (TryGetEffect(definitionId, out Effect reuseEffect))
        {
            AddEffect(reuseEffect);
            return;
        }
        else if (TryCreateEffect(definitionId, out Effect createdEffect))
        {
            AddEffect(createdEffect);
            return;
        }

        Log.Warning(
            this,
            $"Can not create or find reusable effect. Missing data or invalid definition Id '{definitionId}'."
        );


    }

    public void RemoveEffect(string definitionId)
    {
        if (effectDataBase == null)
            return;

        for (int i = 0; i < orderedEffects.Count; i++)
        {

            if (orderedEffects[i].DefinitionId == definitionId)
            {
                ReleaseEffect(orderedEffects[i].Id);
                break;
            }

        }

    }

    private void ProcessEffectDuration()
    {
        if (activeEffects.Count == 0)
            return;

        expiredEffects.Clear();

        foreach ((int id, Effect effect) in activeEffects)
        {

            if (!effect.TryTick(Time.deltaTime))
            {
                expiredEffects.Add(id);
            }

        }

        foreach (int id in expiredEffects)
        {

            ReleaseEffect(id);

        }

    }

    private void ReleaseEffect(int id)
    {
        if (!activeEffects.TryGetValue(id, out Effect effect))
        {
            return;
        }

        effect.RefreshDuration();
        effectDataBase.EffectPool.Add(effect);
        activeEffects.Remove(id);
        orderedEffects.RemoveAll(_effect => _effect.Id == id);
    }

    private void AddEffect(Effect effect)
    {
        activeEffects.Add(effect.Id, effect);
        orderedEffects.Add(effect);

        ReleaseOverloadEffect(effect);
    }

    private bool ReleaseOverloadEffect(Effect effect)
    {
        int effectCount = 0;
        bool releasedEffect = false;
        for (int i = orderedEffects.Count - 1; i >= 0; i--)
        {
            if (orderedEffects[i].DefinitionId != effect.DefinitionId)
                continue;

            effectCount += 1;
            if (effectCount > effect.Stack)
            {
                ReleaseEffect(orderedEffects[i].Id);
                releasedEffect = true;
            }
        }
        return releasedEffect;
    }

    private bool TryGetEffect(string definitionId, out Effect effect)
    {
        effect = effectDataBase.EffectPool.Find(
            effect => effect.DefinitionId == definitionId
        );

        if (effect != null)
        {
            effectDataBase.EffectPool.Remove(effect);
            return true;
        }

        return false;

    }

    private bool TryCreateEffect(string definitionId, out Effect effect)
    {
        effect = null;

        if (string.IsNullOrEmpty(definitionId))
        {
            Log.Warning(this, $"Invalid effect definition '{definitionId}'.");
            return false;
        }
        if (!effectDataBase.DataBase.TryGetValue(definitionId, out EffectDefinition data))
        {
            Log.Warning(this, $"Missing data or invalid definition Id '{definitionId}'.");
            return false;
        }

        effect = new Effect(data);

        return true;
    }

    private void TriggerEventEffectChanges()
    {
        if (activeEffects.Count != previousEffectCount)
        {
            OnEffectChanges?.Invoke();
            previousEffectCount = activeEffects.Count;
        }
    }

}