using IfOnly.Core;

namespace IfOnly.Dialogue
{
    public class EffectProcessor
    {
        private readonly GlobalStateManager stateManager;

        public EffectProcessor(GlobalStateManager stateManager)
        {
            this.stateManager = stateManager;
        }

        public void Apply(EffectData effect)
        {
            if (effect.kind == EffectKind.SetMetLinh)
            {
                if (effect.boolValue)
                {
                    stateManager.MarkMetLinh();
                }

                return;
            }

            stateManager.ModifyStat(effect.statType, effect.amount);
        }

        public void ApplyAll(System.Collections.Generic.IEnumerable<EffectData> effects)
        {
            foreach (var effect in effects)
            {
                Apply(effect);
            }
        }
    }
}
