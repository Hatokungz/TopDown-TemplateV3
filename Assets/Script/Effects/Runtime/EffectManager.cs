using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EffectManagerComponent : BaseBehaviour
{
    [Header("References")]
    [SerializeField] private EffectDataBase effectDataBase;

    [SerializeField] private Dictionary<string, Effect> activeEffects = new();

    public Dictionary<string, Effect> ActiveEffects => activeEffects;

    protected override void Awake()
    {
        base.Awake();
        effectDataBase = FindAnyObjectByType<EffectDataBase>();
    }

    private void Update()
    {
        ProcessEffectDuration();
    }

    public void AddEffect(string definitionId)
    {

        if (TryGetEffect(definitionId, out Effect reuseEffect))
        {
            activeEffects.Add(definitionId, reuseEffect);
            return;

        }
        else if (TryCreateEffect(definitionId, out Effect createdEffect))
        {
            activeEffects.Add(definitionId, createdEffect);
            return;
        }

        Log.Warning(
            this,
            $"Can not create or find reusable effect. Missing data or invalid definition Id '{definitionId}'."
        );


    }

    public void RemoveEffect(string definition)
    {
        ReleaseEffect(definition);
    }

    private void ProcessEffectDuration()
    {
        if (activeEffects.Count == 0)
            return;

        List<string> expiredEffects = new();

        foreach ((string defId, Effect effect) in activeEffects)
        {

            if (!effect.TryTick(Time.deltaTime))
            {
                expiredEffects.Add(defId);
            }

        }

        foreach (string defId in expiredEffects)
        {

            ReleaseEffect(defId);

        }

    }

    private void ReleaseEffect(string definitionId)
    {
        Effect effect = activeEffects[definitionId];
        effect.RefreshDuration();
        effectDataBase.EffectPool.Add(effect);
        activeEffects.Remove(definitionId);
    }

    private bool TryGetEffect(string definitionId, out Effect effect)
    {
        effect = effectDataBase.EffectPool.FirstOrDefault(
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

}