using System.Collections.Generic;
using IfOnly.Dialogue;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.Shipper
{
    public class ShipperRoutePopup : MonoBehaviour
    {
        [SerializeField] private ShipperManager shipperManager;
        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform optionContainer;
        [SerializeField] private Button optionButtonPrefab;

        private readonly List<Button> spawnedButtons = new();
        private string nextNodeId;

        private void Awake()
        {
            Hide();
        }

        public void Show(string routeNextNodeId)
        {
            nextNodeId = routeNextNodeId;
            ClearOptions();
            panel.SetActive(true);
            optionButtonPrefab.gameObject.SetActive(false);

            foreach (var option in shipperManager.RouteOptions)
            {
                var button = Instantiate(optionButtonPrefab, optionContainer);
                button.gameObject.SetActive(true);

                var text = button.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = $"{option.label}\nMoney {option.moneyDelta:+#;-#;0}  Energy {option.energyDelta:+#;-#;0}  Stress {option.stressDelta:+#;-#;0}";
                }

                button.onClick.AddListener(() =>
                {
                    shipperManager.ApplyRoute(option);
                    Hide();
                    if (dialogueRunner != null && !string.IsNullOrWhiteSpace(nextNodeId))
                    {
                        dialogueRunner.StartNode(nextNodeId);
                    }
                });

                spawnedButtons.Add(button);
            }
        }

        public void Bind(DialogueRunner runner)
        {
            dialogueRunner = runner;
        }

        public void Hide()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        private void ClearOptions()
        {
            foreach (var button in spawnedButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            spawnedButtons.Clear();
        }
    }
}
