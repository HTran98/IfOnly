using System.Collections.Generic;
using IfOnly.Core;
using IfOnly.Dialogue;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class DialogueView : MonoBehaviour
    {
        [Header("Dialogue")]
        [SerializeField] private Text speakerText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Button advanceButton;

        [Header("Choices")]
        [SerializeField] private Transform choiceContainer;
        [SerializeField] private Button choiceButtonPrefab;

        [Header("Stats")]
        [SerializeField] private Text energyText;
        [SerializeField] private Text stressText;
        [SerializeField] private Text moneyText;
        [SerializeField] private Text affectionText;

        [Header("Ending")]
        [SerializeField] private GameObject endingPanel;
        [SerializeField] private Text endingTitleText;
        [SerializeField] private Text endingBodyText;
        [SerializeField] private AudioManager audioManager;

        private DialogueRunner runner;
        private GlobalStateManager stateManager;

        public void Bind(DialogueRunner dialogueRunner, GlobalStateManager globalStateManager)
        {
            runner = dialogueRunner;
            stateManager = globalStateManager;
            if (audioManager == null)
            {
                audioManager = FindFirstObjectByType<AudioManager>();
            }

            advanceButton.onClick.RemoveListener(OnAdvanceClicked);
            advanceButton.onClick.AddListener(OnAdvanceClicked);
            stateManager.OnStatChanged += OnStatChanged;
            RefreshAllStats();
            HideChoices();
        }

        private void OnDestroy()
        {
            if (stateManager != null)
            {
                stateManager.OnStatChanged -= OnStatChanged;
            }
        }

        public void ShowLine(DialogueLine line)
        {
            endingPanel.SetActive(false);
            HideChoices();
            speakerText.text = string.IsNullOrWhiteSpace(line.speaker) ? "" : line.speaker;
            bodyText.text = line.text;
            advanceButton.interactable = true;
        }

        public void ShowChoices(IReadOnlyList<ChoiceData> choices, ConditionEvaluator evaluator)
        {
            ClearChoices();
            advanceButton.interactable = false;

            foreach (var choice in choices)
            {
                var button = Instantiate(choiceButtonPrefab, choiceContainer);
                button.gameObject.SetActive(true);
                var label = button.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = choice.text;
                }

                var available = evaluator.AreMet(choice.conditions);
                button.interactable = available;
                button.onClick.AddListener(() =>
                {
                    audioManager?.PlaySfx("sfx_choice_select");
                    runner.SelectChoice(choice);
                });
            }
        }

        public void ShowEnding(string title, string body)
        {
            HideChoices();
            advanceButton.interactable = false;
            endingPanel.SetActive(true);
            endingTitleText.text = title;
            endingBodyText.text = body;
        }

        private void OnAdvanceClicked()
        {
            audioManager?.PlaySfx("sfx_ui_tap");
            runner.Advance();
        }

        private void OnStatChanged(StatType statType, int value)
        {
            SetStatText(statType, value);
        }

        private void RefreshAllStats()
        {
            SetStatText(StatType.Energy, stateManager.GetStat(StatType.Energy));
            SetStatText(StatType.Stress, stateManager.GetStat(StatType.Stress));
            SetStatText(StatType.Money, stateManager.GetStat(StatType.Money));
            SetStatText(StatType.Affection, stateManager.GetStat(StatType.Affection));
        }

        private void SetStatText(StatType statType, int value)
        {
            var text = statType switch
            {
                StatType.Energy => energyText,
                StatType.Stress => stressText,
                StatType.Money => moneyText,
                StatType.Affection => affectionText,
                _ => null
            };

            if (text != null)
            {
                text.text = $"{statType}: {value}";
            }
        }

        private void HideChoices()
        {
            ClearChoices();
            choiceButtonPrefab.gameObject.SetActive(false);
            advanceButton.interactable = true;
        }

        private void ClearChoices()
        {
            for (var i = choiceContainer.childCount - 1; i >= 0; i--)
            {
                var child = choiceContainer.GetChild(i);
                if (child.gameObject == choiceButtonPrefab.gameObject)
                {
                    continue;
                }

                Destroy(child.gameObject);
            }
        }
    }
}
