using System;
using UnityEngine;

namespace IfOnly.Core
{
    public class GlobalStateManager : MonoBehaviour
    {
        public static GlobalStateManager Instance { get; private set; }

        [SerializeField] private GameState state = new();

        public GameState State => state;

        public event Action<StatType, int> OnStatChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public int GetStat(StatType statType)
        {
            return state.GetStat(statType);
        }

        public void ModifyStat(StatType statType, int delta)
        {
            state.ModifyStat(statType, delta);
            OnStatChanged?.Invoke(statType, state.GetStat(statType));
        }

        public void SetStat(StatType statType, int value)
        {
            state.SetStat(statType, value);
            OnStatChanged?.Invoke(statType, state.GetStat(statType));
        }

        public void SetCurrentNode(string nodeId)
        {
            if (!string.IsNullOrWhiteSpace(nodeId))
            {
                state.currentNodeId = nodeId;
            }
        }

        public void ResetState()
        {
            state.ApplySaveData(new GameState().ToSaveData());
            OnStatChanged?.Invoke(StatType.Energy, state.energy);
            OnStatChanged?.Invoke(StatType.Stress, state.stress);
            OnStatChanged?.Invoke(StatType.Money, state.money);
            OnStatChanged?.Invoke(StatType.Affection, state.affection);
        }

        public void MarkMetLinh()
        {
            state.metLinh = true;
        }

        public void SetMetLinh(bool value)
        {
            state.metLinh = value;
        }

        [ContextMenu("Debug +10 Energy")]
        private void DebugAddEnergy()
        {
            ModifyStat(StatType.Energy, 10);
        }

        [ContextMenu("Debug +10 Stress")]
        private void DebugAddStress()
        {
            ModifyStat(StatType.Stress, 10);
        }
    }
}
