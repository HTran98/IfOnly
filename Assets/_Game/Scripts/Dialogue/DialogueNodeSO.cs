using System.Collections.Generic;
using UnityEngine;

namespace IfOnly.Dialogue
{
    [CreateAssetMenu(fileName = "dialogue_node", menuName = "IfOnly/Dialogue Node")]
    public class DialogueNodeSO : ScriptableObject
    {
        public string nodeId;
        public NodeType nodeType = NodeType.Dialogue;
        public string backgroundId;
        public string musicId;
        public string ambienceId;
        public bool showShipperRoutePopup;
        public string shipperRouteNextNodeId;
        public List<DialogueLine> lines = new();
        public List<ChoiceData> choices = new();
        public string autoNextNodeId;
        public string endingTitle;
        [TextArea(3, 8)] public string endingBody;
    }
}
