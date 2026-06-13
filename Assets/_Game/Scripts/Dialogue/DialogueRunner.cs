using System.Collections.Generic;
using IfOnly.Core;
using IfOnly.Shipper;
using IfOnly.UI;
using UnityEngine;

namespace IfOnly.Dialogue
{
    public class DialogueRunner : MonoBehaviour
    {
        [SerializeField] private List<DialogueNodeSO> nodes = new();
        [SerializeField] private DialogueView dialogueView;
        [SerializeField] private BackgroundRenderer backgroundRenderer;
        [SerializeField] private CharacterDisplay characterDisplay;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private SaveLoadManager saveLoadManager;
        [SerializeField] private ShipperRoutePopup shipperRoutePopup;
        [SerializeField] private bool autosaveOnNodeStart = true;
        [SerializeField] private bool loadSaveOnStart = true;
        [SerializeField] private bool startAutomatically = true;
        [SerializeField] private DialogueNodeRegistry nodeRegistry;
        [SerializeField] private string firstNodeId = "meta_interview_start";

        private readonly Dictionary<string, DialogueNodeSO> nodeLookup = new();
        private GlobalStateManager stateManager;
        private ConditionEvaluator conditionEvaluator;
        private EffectProcessor effectProcessor;
        private DialogueNodeSO currentNode;
        private int lineIndex;

        private void Awake()
        {
            RebuildNodeLookup();
        }

        private void Start()
        {
            stateManager = GlobalStateManager.Instance;
            if (saveLoadManager == null)
            {
                saveLoadManager = FindFirstObjectByType<SaveLoadManager>();
            }

            conditionEvaluator = new ConditionEvaluator(stateManager.State);
            effectProcessor = new EffectProcessor(stateManager);
            dialogueView.Bind(this, stateManager);
            if (shipperRoutePopup != null)
            {
                shipperRoutePopup.Bind(this);
            }

            if (loadSaveOnStart && saveLoadManager != null)
            {
                saveLoadManager.Load();
            }

            if (startAutomatically)
            {
                StartNode(stateManager.State.currentNodeId);
            }
        }

        public bool StartNode(string nodeId)
        {
            if (nodeLookup.Count == 0)
            {
                RebuildNodeLookup();
            }

            if (!nodeLookup.TryGetValue(nodeId, out currentNode))
            {
                Debug.LogError($"Dialogue node not found: {nodeId}. Bound nodes: {nodeLookup.Count}. Re-run IfOnly/Setup/Create Bootstrap Scene.");
                return false;
            }

            stateManager.SetCurrentNode(nodeId);
            lineIndex = 0;
            saveLoadManager?.SetLifecycleAutosaveEnabled(true);

            if (autosaveOnNodeStart && saveLoadManager != null)
            {
                saveLoadManager.Save();
            }

            if (backgroundRenderer != null)
            {
                backgroundRenderer.Show(currentNode.backgroundId);
            }

            if (audioManager != null)
            {
                audioManager.PlayMusic(currentNode.musicId);
                audioManager.PlayAmbience(currentNode.ambienceId);
            }

            if (currentNode.nodeType == NodeType.Ending)
            {
                dialogueView.ShowEnding(currentNode.endingTitle, currentNode.endingBody);
                return true;
            }

            if (currentNode.nodeType == NodeType.AutoTransition)
            {
                return StartNode(currentNode.autoNextNodeId);
            }

            ShowCurrentLine();

            if (currentNode.showShipperRoutePopup && shipperRoutePopup != null)
            {
                shipperRoutePopup.Show(currentNode.shipperRouteNextNodeId);
            }

            return true;
        }

        public void Advance()
        {
            if (currentNode == null || currentNode.nodeType == NodeType.Ending)
            {
                return;
            }

            if (lineIndex < currentNode.lines.Count - 1)
            {
                lineIndex++;
                ShowCurrentLine();
                return;
            }

            if (currentNode.choices.Count > 0)
            {
                dialogueView.ShowChoices(currentNode.choices, conditionEvaluator);
                return;
            }

            if (!string.IsNullOrWhiteSpace(currentNode.autoNextNodeId))
            {
                StartNode(currentNode.autoNextNodeId);
            }
        }

        public void SelectChoice(ChoiceData choice)
        {
            if (!conditionEvaluator.AreMet(choice.conditions))
            {
                return;
            }

            effectProcessor.ApplyAll(choice.effects);
            StartNode(choice.nextNodeId);
        }

        public void SaveGame()
        {
            saveLoadManager?.Save();
        }

        public void LoadGame()
        {
            TryLoadGame();
        }

        public bool TryLoadGame()
        {
            if (saveLoadManager != null && saveLoadManager.Load())
            {
                return StartNode(stateManager.State.currentNodeId);
            }

            return false;
        }

        public void NewGame()
        {
            TryNewGame();
        }

        public bool TryNewGame()
        {
            saveLoadManager?.DeleteSave();
            stateManager.ResetState();
            return StartNode(firstNodeId);
        }

        public void JumpToNode(string nodeId)
        {
            StartNode(nodeId);
        }

        private void ShowCurrentLine()
        {
            if (currentNode.lines.Count == 0)
            {
                Advance();
                return;
            }

            var line = currentNode.lines[Mathf.Clamp(lineIndex, 0, currentNode.lines.Count - 1)];
            dialogueView.ShowLine(line);

            if (characterDisplay != null)
            {
                characterDisplay.Show(line.characterId, line.expression);
            }
        }

        private void RebuildNodeLookup()
        {
            nodeLookup.Clear();
            if (nodes.Count == 0 || nodes.TrueForAll(node => node == null))
            {
                LoadNodesFromRegistry();
            }

            foreach (var node in nodes)
            {
                if (node != null && !string.IsNullOrWhiteSpace(node.nodeId))
                {
                    nodeLookup[node.nodeId] = node;
                }
            }
        }

        private void LoadNodesFromRegistry()
        {
            if (nodeRegistry == null)
            {
                nodeRegistry = Resources.Load<DialogueNodeRegistry>("DialogueNodeRegistry");
            }

            if (nodeRegistry != null && nodeRegistry.nodes.Count > 0)
            {
                nodes = new List<DialogueNodeSO>(nodeRegistry.nodes);
            }
        }
    }
}
