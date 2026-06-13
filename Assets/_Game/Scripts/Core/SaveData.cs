using System;

namespace IfOnly.Core
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int energy;
        public int stress;
        public int money;
        public int affection;
        public string currentNodeId;
        public bool metLinh;
    }
}
