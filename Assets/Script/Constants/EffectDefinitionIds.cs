using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Game.Constants
{
    public static class EffectDefinitionIds
    {
        public static readonly string CombatMovePenalty = "combat_movement_penalty";
        public static readonly string SpeedUp = "speed_up";

        public static List<string> GetAllEffectId()
        {
            FieldInfo[] fields = typeof(EffectDefinitionIds).GetFields(BindingFlags.Public | BindingFlags.Static);

            List<string> effectIds = new();

            foreach (FieldInfo field in fields)
            {
                if (field.FieldType != typeof(string))
                    continue;

                string definitionId = (string)field.GetValue(null);

                effectIds.Add(definitionId);
            }

            return effectIds;
        }
    }
}