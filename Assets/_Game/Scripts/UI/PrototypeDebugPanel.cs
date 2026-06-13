using IfOnly.Core;
using IfOnly.Dialogue;
using UnityEngine;

namespace IfOnly.UI
{
    public class PrototypeDebugPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private ContentAdvisoryModal contentAdvisoryModal;
        [SerializeField] private PauseMenu pauseMenu;

        private GlobalStateManager StateManager => GlobalStateManager.Instance;

        private void Awake()
        {
            Hide();
        }

        public void Toggle()
        {
            panel.SetActive(!panel.activeSelf);
        }

        public void Hide()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        public void JumpToStart()
        {
            StateManager.ResetState();
            dialogueRunner.JumpToNode("meta_interview_start");
            CloseDebugAndPause();
        }

        public void JumpToCollapseSavedTest()
        {
            StateManager.ResetState();
            StateManager.SetMetLinh(true);
            StateManager.SetStat(StatType.Affection, 30);
            dialogueRunner.JumpToNode("b1_collapse_trigger");
            CloseDebugAndPause();
        }

        public void JumpToCollapseHospitalTest()
        {
            StateManager.ResetState();
            StateManager.SetMetLinh(false);
            StateManager.SetStat(StatType.Affection, 0);
            dialogueRunner.JumpToNode("b1_collapse_trigger");
            CloseDebugAndPause();
        }

        public void JumpToShipper()
        {
            StateManager.ResetState();
            dialogueRunner.JumpToNode("b1_shipper_start");
            CloseDebugAndPause();
        }

        public void ResetContentAdvisory()
        {
            contentAdvisoryModal.ResetSeen();
            CloseDebugAndPause();
        }

        private void CloseDebugAndPause()
        {
            Hide();
            if (pauseMenu != null)
            {
                pauseMenu.Hide();
            }
        }
    }
}
