using System;
using UnityEngine;

namespace IfOnly.Core
{
    [Serializable]
    public class GameState
    {
        [Range(0, 100)] public int energy = 70;
        [Range(0, 100)] public int stress = 15;
        public int money = 2000000;
        [Range(0, 100)] public int affection = 0;
        public string currentNodeId = "meta_interview_start";
        public bool metLinh;

        public int GetStat(StatType statType)
        {
            return statType switch
            {
                StatType.Energy => energy,
                StatType.Stress => stress,
                StatType.Money => money,
                StatType.Affection => affection,
                _ => 0
            };
        }

        public void SetStat(StatType statType, int value)
        {
            switch (statType)
            {
                case StatType.Energy:
                    energy = Mathf.Clamp(value, 0, 100);
                    break;
                case StatType.Stress:
                    stress = Mathf.Clamp(value, 0, 100);
                    break;
                case StatType.Money:
                    money = Mathf.Max(0, value);
                    break;
                case StatType.Affection:
                    affection = Mathf.Clamp(value, 0, 100);
                    break;
            }
        }

        public void ModifyStat(StatType statType, int delta)
        {
            SetStat(statType, GetStat(statType) + delta);
        }

        public SaveData ToSaveData()
        {
            return new SaveData
            {
                energy = energy,
                stress = stress,
                money = money,
                affection = affection,
                currentNodeId = currentNodeId,
                metLinh = metLinh
            };
        }

        public void ApplySaveData(SaveData data)
        {
            energy = data.energy;
            stress = data.stress;
            money = data.money;
            affection = data.affection;
            currentNodeId = string.IsNullOrWhiteSpace(data.currentNodeId) ? currentNodeId : data.currentNodeId;
            metLinh = data.metLinh;
        }
    }
}
