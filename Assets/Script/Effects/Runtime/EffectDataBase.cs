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

    [SerializeField] private Dictionary<string, EffectDefinition> dataBase = new();

    public static EffectDataBase Instance { get; private set; }
    public List<string> EffectIds { get; private set; } = new();
    internal Dictionary<string, EffectDefinition> DataBase => dataBase;

    protected override void Awake()
    {
        base.Awake();
        InitializeSelf();
        InitializeEffectDefinition();
    }

    private void InitializeSelf()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void InitializeEffectDefinition()
    {

        EffectIds = EffectDefinitionIds.GetAllEffectId();
        string filePath = GetFilePath();

        try
        {
            
            XDocument document = XDocument.Load(filePath);

            XElement root = document.Root;

            if (root == null)
            {
                Log.Error(this, $"XML file '{EFFECT_FILE_NAME}' doesn't have root element.");
                return;
            }

            foreach (XElement effect in root.Elements("effect"))
            {

                string definitionId = (string)effect.Attribute("id");
                definitionId = definitionId?.Trim();

                if (string.IsNullOrEmpty(definitionId))
                {
                    Log.Error(this, "Effect definition has missing or empty.");
                    continue;
                }

                if (dataBase.ContainsKey(definitionId))
                {
                    Log.Warning(this, $"Duplicate definition id. '{definitionId}'");
                    continue;
                }

                string valueText = (string)effect.Element("value");
                string durationText = (string)effect.Element("duration");
                string priorityText = (string)effect.Element("effectPriority");

                if (
                    !EffectIds.Contains(definitionId) ||

                    !Enum.TryParse((string)effect.Element("effectType"), true, out EffectType effectType) ||
                    !Enum.IsDefined(typeof(EffectType), effectType) ||

                    !Enum.TryParse((string)effect.Element("affectedStat"), true, out AffectedStat affectedStat) ||
                    !Enum.IsDefined(typeof(AffectedStat), affectedStat) ||

                    !Enum.TryParse((string)effect.Element("modifierType"), true, out ModifierType modifierType) ||
                    !Enum.IsDefined(typeof(ModifierType), modifierType) ||

                    !float.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ||
                    !float.IsFinite(value) ||

                    !float.TryParse(durationText, NumberStyles.Float, CultureInfo.InvariantCulture, out float duration) ||
                    !float.IsFinite(duration) ||

                    !int.TryParse(priorityText, out int effectPriority)
                )
                {
                    string WarningText = $"Invaild effect definition. Id: '{definitionId}'";
                    Log.Warning(this, WarningText);
                    continue;
                }

                if (effectPriority < 0)
                {
                    Log.Warning(this, $"Invalid effect priority. Effect Priority: '{effectPriority}'");
                    continue;
                }

                dataBase.Add(definitionId, new EffectDefinition
                {
                    definitionId = definitionId,
                    effectType = effectType,
                    affectedStat = affectedStat,
                    modifierType = modifierType,
                    value = value,
                    duration = duration,
                    effectPriority = effectPriority
                });
                Log.Info(this, $"Effect definition id '{definitionId}' added.");

            }
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is System.Xml.XmlException
        )
        {
            Log.Error(this, $"Failed to load effect definitions. {ex.Message}");
            return;
        }

    }
    private string GetFilePath()
    {
        return Path.Combine(Application.dataPath, "Data", EFFECT_FILE_NAME);
    }

}
