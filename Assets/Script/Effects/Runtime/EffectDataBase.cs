using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using Game.Constants;
using UnityEngine;

public class EffectDataBase : MonoBehaviour
{

    const string EFFECT_FILE_NAME = "EffectDefinitions.xml";

    [Header("Effect Lists")]
    [SerializeField] private Dictionary<string, EffectDefinition> dataBase = new();
    [SerializeField] private List<Effect> effectPool = new();

    private List<string> EffectIds = new();

    public static EffectDataBase Instance { get; private set; }
    internal IReadOnlyDictionary<string, EffectDefinition> DataBase => dataBase;
    internal List<Effect> EffectPool => effectPool;

    private void Awake()
    {
        if (!InitializeSelf())
            return;

        InitializeEffectDefinition();
    }

    private bool InitializeSelf()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return false;
        }
        Instance = this;
        return true;
    }

    private void InitializeEffectDefinition()
    {

        EffectIds = EffectDefinitionIds.GetAllEffectId();

        if (!TryLoadFile(out XDocument document))
            return;

        XElement root = document.Root;
        if (root == null)
        {
            Log.Error(this, $"XML file '{EFFECT_FILE_NAME}' doesn't have root element.");
            return;
        }

        foreach (XElement effect in root.Elements("effect"))
        {

            if (!TryRegisterEffectDefinition(effect))
                continue;

        }

    }

    private bool TryLoadFile(out XDocument document)
    {
        try
        {
            document = XDocument.Load(GetFilePath());
            return true;
        }
        catch (Exception e) when (
            e is IOException ||
            e is UnauthorizedAccessException ||
            e is System.Xml.XmlException
        )
        {
            Log.Error(this, $"Failed to load effect definition. {e.Message}");
            document = null;
            return false;
        }
    }
    private string GetFilePath()
    {
        return Path.Combine(Application.dataPath, "Data", EFFECT_FILE_NAME);
    }

    private bool TryRegisterEffectDefinition(XElement effect)
    {
        string definitionId = ((string)effect.Attribute("id"))?.Trim();

        if (!ValidateDefinitionId(definitionId))
            return false;

        XElement modifier = effect.Element("modifier");

        string effectTypeText = ((string)effect.Attribute("type"))?.Trim();
        string priorityText = ((string)effect.Attribute("priority"))?.Trim();

        string affectedStatText = ((string)modifier.Attribute("stat"))?.Trim();
        string modifierTypeText = ((string)modifier.Attribute("type"))?.Trim();
        string valueText = ((string)modifier.Attribute("value"))?.Trim();

        string durationText = ((string)effect.Element("duration"))?.Trim();
        string stackText = ((string)effect.Element("stack").Attribute("max"))?.Trim();

        if (
            !EffectIds.Contains(definitionId) ||

            !Enum.TryParse(effectTypeText, true, out EffectType effectType) ||
            !Enum.IsDefined(typeof(EffectType), effectType) ||

            !Enum.TryParse(affectedStatText, true, out AffectedStat affectedStat) ||
            !Enum.IsDefined(typeof(AffectedStat), affectedStat) ||

            !Enum.TryParse(modifierTypeText, true, out ModifierType modifierType) ||
            !Enum.IsDefined(typeof(ModifierType), modifierType) ||

            !float.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ||
            !float.IsFinite(value) ||

            !float.TryParse(durationText, NumberStyles.Float, CultureInfo.InvariantCulture, out float duration) ||
            !float.IsFinite(duration) ||

            !int.TryParse(stackText, out int stack) ||

            !int.TryParse(priorityText, out int effectPriority)
        )
        {
            string WarningText = $"Invaild effect definition. Id: '{definitionId}'";
            Log.Warning(this, WarningText);
            return false;
        }

        if (!ValidateNumbericValue(duration, stack, effectPriority))
            return false;

        dataBase.Add(definitionId, new EffectDefinition
        {
            definitionId = definitionId,
            effectType = effectType,
            affectedStat = affectedStat,
            modifierType = modifierType,
            value = value,
            duration = duration,
            stack = stack,
            effectPriority = effectPriority
        });
        Log.Info(this, $"Effect definition id '{definitionId}' added.");
        return true;
    }

    private bool ValidateDefinitionId(string definitionId)
    {
        if (string.IsNullOrEmpty(definitionId))
        {
            Log.Error(this, "Effect definition has missing or empty.");
            return false;
        }

        if (dataBase.ContainsKey(definitionId))
        {
            Log.Warning(this, $"Duplicate definition id. '{definitionId}'");
            return false;
        }

        return true;
    }

    private bool ValidateNumbericValue(float duration, int stack, int effectPriority)
    {
        if (duration < 0)
        {
            Log.Warning(this, $"Invalid duration value. '{duration}'");
            return false;
        }

        if (stack < 1)
        {
            Log.Warning(this, $"Invalid stack count. {stack}");
            return false;
        }

        if (effectPriority < 0)
        {
            Log.Warning(this, $"Invalid effect priority. '{effectPriority}'");
            return false;
        }

        return true;
    }

}
