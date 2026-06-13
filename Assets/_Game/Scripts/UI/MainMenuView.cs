using IfOnly.Core;
using IfOnly.Dialogue;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button continueButton;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private SaveLoadManager saveLoadManager;
        [SerializeField] private ContentAdvisoryModal contentAdvisoryModal;
        [SerializeField] private PauseMenu settingsMenu;

        private void Start()
        {
            Refresh();
            if (panel != null)
            {
                panel.SetActive(true);
            }
        }

        public void NewGame()
        {
            Time.timeScale = 1f;
            if (dialogueRunner == null)
            {
                Debug.LogError("[IfOnly] MainMenuView cannot start a new game because DialogueRunner is not assigned. Re-run IfOnly/Setup/Create Bootstrap Scene.");
                ShowMenu();
                return;
            }

            if (!dialogueRunner.TryNewGame())
            {
                Debug.LogError("[IfOnly] New Game was clicked, but DialogueRunner failed to start the first node. Check Console for the missing node or run IfOnly/Setup/Repair Bootstrap Dialogue Nodes.");
                ShowMenu();
                Refresh();
                return;
            }

            HideMenu();
            var advisoryShown = contentAdvisoryModal != null && contentAdvisoryModal.ShowIfNeeded();
            Debug.Log(advisoryShown
                ? "[IfOnly] New Game started. Content advisory is visible; press 'Toi da hieu' to reveal gameplay."
                : "[IfOnly] New Game started and gameplay is visible.");
            Refresh();
        }

        public void ContinueGame()
        {
            Time.timeScale = 1f;
            HideMenu();

            if (saveLoadManager != null && saveLoadManager.HasSave())
            {
                if (dialogueRunner == null)
                {
                    Debug.LogError("[IfOnly] MainMenuView cannot continue because DialogueRunner is not assigned. Re-run IfOnly/Setup/Create Bootstrap Scene.");
                    ShowMenu();
                    Refresh();
                    return;
                }

                if (!dialogueRunner.TryLoadGame())
                {
                    ShowMenu();
                    Refresh();
                    return;
                }
            }
            else
            {
                if (dialogueRunner == null)
                {
                    Debug.LogError("[IfOnly] MainMenuView cannot start a fallback new game because DialogueRunner is not assigned. Re-run IfOnly/Setup/Create Bootstrap Scene.");
                    ShowMenu();
                    Refresh();
                    return;
                }

                if (!dialogueRunner.TryNewGame())
                {
                    ShowMenu();
                    Refresh();
                    return;
                }

                contentAdvisoryModal?.ShowIfNeeded();
            }

            Refresh();
        }

        public void OpenSettings()
        {
            settingsMenu.Toggle();
        }

        private void Refresh()
        {
            if (continueButton != null && saveLoadManager != null)
            {
                continueButton.interactable = saveLoadManager.HasSave();
            }
        }

        private void ShowMenu()
        {
            if (panel != null)
            {
                panel.SetActive(true);
            }
        }

        private void HideMenu()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }
}
