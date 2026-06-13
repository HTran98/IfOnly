using System;
using System.Collections.Generic;

namespace IfOnly.Dialogue
{
    [Serializable]
    public class ChoiceData
    {
        public string text;
        public string nextNodeId;
        public List<ConditionData> conditions = new();
        public List<EffectData> effects = new();
    }
}
