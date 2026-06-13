using System;
using IfOnly.Core;

namespace IfOnly.Dialogue
{
    public enum EffectKind
    {
        StatDelta,
        SetMetLinh
    }

    [Serializable]
    public class EffectData
    {
        public EffectKind kind = EffectKind.StatDelta;
        public StatType statType = StatType.Energy;
        public int amount;
        public bool boolValue = true;
    }
}
