#if UNITY_EDITOR
using IfOnly.Core;
using IfOnly.Dialogue;
using UnityEditor;
using UnityEngine;

namespace IfOnly.EditorTools
{
    public static class IfOnlyCoreSelfTestTool
    {
        [MenuItem("IfOnly/QA/Run Core Self Tests")]
        public static void RunCoreSelfTests()
        {
            var failures = 0;

            failures += ExpectStatClamps() ? 0 : 1;
            failures += ExpectMoneyNonNegative() ? 0 : 1;
            failures += ExpectAffectionGate() ? 0 : 1;
            failures += ExpectEvaluatorUsesResetStateInstance() ? 0 : 1;
            failures += ExpectSaveRoundTrip() ? 0 : 1;

            if (failures > 0)
            {
                Debug.LogError($"[IfOnly QA] Core self tests failed: {failures}");
                return;
            }

            Debug.Log("[IfOnly QA] Core self tests passed.");
        }

        private static bool ExpectStatClamps()
        {
            var state = new GameState();
            state.ModifyStat(StatType.Energy, -999);
            state.ModifyStat(StatType.Stress, 999);
            state.ModifyStat(StatType.Affection, 999);

            return Check(state.energy == 0, "Energy should clamp to 0.")
                   & Check(state.stress == 100, "Stress should clamp to 100.")
                   & Check(state.affection == 100, "Affection should clamp to 100.");
        }

        private static bool ExpectMoneyNonNegative()
        {
            var state = new GameState();
            state.ModifyStat(StatType.Money, -99999999);

            return Check(state.money == 0, "Money should not go below 0.");
        }

        private static bool ExpectAffectionGate()
        {
            var state = new GameState { affection = 30, metLinh = true };
            var evaluator = new ConditionEvaluator(state);
            var affectionGate = new ConditionData
            {
                kind = ConditionKind.Stat,
                statType = StatType.Affection,
                comparison = ConditionOperator.GreaterOrEqual,
                value = 30
            };
            var metLinhGate = new ConditionData
            {
                kind = ConditionKind.MetLinh,
                comparison = ConditionOperator.Equal,
                value = 1
            };

            return Check(evaluator.IsMet(affectionGate), "Affection >= 30 gate should pass.")
                   & Check(evaluator.IsMet(metLinhGate), "met_linh gate should pass.");
        }

        private static bool ExpectEvaluatorUsesResetStateInstance()
        {
            var managerObject = new GameObject("IfOnlyCoreSelfTest_GlobalState");
            var manager = managerObject.AddComponent<GlobalStateManager>();
            var evaluator = new ConditionEvaluator(manager.State);

            manager.SetStat(StatType.Affection, 99);
            manager.ResetState();

            var result = evaluator.IsMet(new ConditionData
            {
                kind = ConditionKind.Stat,
                statType = StatType.Affection,
                comparison = ConditionOperator.Equal,
                value = 0
            });

            Object.DestroyImmediate(managerObject);
            return Check(result, "ConditionEvaluator should observe reset state on same GameState instance.");
        }

        private static bool ExpectSaveRoundTrip()
        {
            var state = new GameState
            {
                energy = 42,
                stress = 35,
                money = 123456,
                affection = 31,
                currentNodeId = "b1_collapse_trigger",
                metLinh = true
            };

            var copy = new GameState();
            copy.ApplySaveData(state.ToSaveData());

            return Check(copy.energy == state.energy, "Energy should roundtrip.")
                   & Check(copy.stress == state.stress, "Stress should roundtrip.")
                   & Check(copy.money == state.money, "Money should roundtrip.")
                   & Check(copy.affection == state.affection, "Affection should roundtrip.")
                   & Check(copy.currentNodeId == state.currentNodeId, "Current node should roundtrip.")
                   & Check(copy.metLinh == state.metLinh, "met_linh should roundtrip.");
        }

        private static bool Check(bool condition, string message)
        {
            if (!condition)
            {
                Debug.LogError("[IfOnly QA] " + message);
            }

            return condition;
        }
    }
}
#endif
