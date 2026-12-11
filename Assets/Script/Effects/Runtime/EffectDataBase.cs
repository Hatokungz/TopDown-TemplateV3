using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using Game.Constants;
using UnityEngine;

public class EffectDataBase : BaseBehaviour
{

    const string EFFECT_FILE_NAME = "EffectDefinitions.xml";
    const string REQUIRE = null;

    [Header("Effect Lists")]
    [SerializeField] private Dictionary<string, EffectDefinition> dataBase = new();
    [SerializeField] private List<Effect> effectPool = new();

    private List<string> EffectIds = new();

    public static EffectDataBase Instance { get; private set; }
    internal IReadOnlyDictionary<string, EffectDefinition> DataBase => dataBase;
    internal List<Effect> EffectPool => effectPool;

    protected override void Awake()
    {
        if (!InitializeSelf())
            return;

        base.Awake();

        InitializeEffectDefinition();
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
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
        string definitionId = GetValueText(effect.Attribute("id"));

        if (!ValidateDefinitionId(definitionId))
            return false;

        XElement modifier = effect.Element("modifier");

        string effectTypeText = GetValueText(effect.Attribute("type"));
        string priorityText = GetValueText(effect.Attribute("priority"), "0");

        string affectedStatText = GetValueText(modifier.Attribute("stat"));
        string modifierTypeText = GetValueText(modifier.Attribute("type"));
        string valueText = GetValueText(modifier.Attribute("value"));

        string durationText = GetValueText(effect.Element("duration"));
        string stackText = GetValueText(effect.Element("stack").Attribute("max"));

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

    private string GetValueText(XAttribute attribute, string defaultText = null)
    {
        string text = ((string)attribute)?.Trim();
        return string.IsNullOrEmpty(text) ? defaultText : text;
    }
    private string GetValueText(XElement element, string defaultText = null)
    {
        string text = ((string)element)?.Trim();
        return string.IsNullOrEmpty(text) ? defaultText : text;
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
