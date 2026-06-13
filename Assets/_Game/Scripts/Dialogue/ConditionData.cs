using System;
using IfOnly.Core;

namespace IfOnly.Dialogue
{
    public enum ConditionOperator
    {
        GreaterOrEqual,
        LessOrEqual,
        Equal,
        NotEqual
    }

    public enum ConditionKind
    {
        Stat,
        MetLinh
    }

    [Serializable]
    public class ConditionData
    {
        public ConditionKind kind = ConditionKind.Stat;
        public StatType statType = StatType.Energy;
        public ConditionOperator comparison = ConditionOperator.GreaterOrEqual;
        public int value;
    }
}
