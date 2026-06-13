using IfOnly.Core;

namespace IfOnly.Dialogue
{
    public class ConditionEvaluator
    {
        private readonly GameState state;

        public ConditionEvaluator(GameState state)
        {
            this.state = state;
        }

        public bool IsMet(ConditionData condition)
        {
            if (condition.kind == ConditionKind.MetLinh)
            {
                return Compare(state.metLinh ? 1 : 0, condition.comparison, condition.value);
            }

            return Compare(state.GetStat(condition.statType), condition.comparison, condition.value);
        }

        public bool AreMet(System.Collections.Generic.IEnumerable<ConditionData> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!IsMet(condition))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Compare(int left, ConditionOperator comparison, int right)
        {
            return comparison switch
            {
                ConditionOperator.GreaterOrEqual => left >= right,
                ConditionOperator.LessOrEqual => left <= right,
                ConditionOperator.Equal => left == right,
                ConditionOperator.NotEqual => left != right,
                _ => false
            };
        }
    }
}
