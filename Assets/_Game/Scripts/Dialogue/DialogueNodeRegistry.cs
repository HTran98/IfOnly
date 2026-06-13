using System.Collections.Generic;
using UnityEngine;

namespace IfOnly.Dialogue
{
    public class DialogueNodeRegistry : ScriptableObject
    {
        public List<DialogueNodeSO> nodes = new();
    }
}
