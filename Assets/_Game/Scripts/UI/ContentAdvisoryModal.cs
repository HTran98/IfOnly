using UnityEngine;

namespace IfOnly.UI
{
    public class ContentAdvisoryModal : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private bool showOnStart = true;

        private const string SeenKey = "IfOnly.ContentAdvisorySeen";

        private void Start()
        {
            if (showOnStart)
            {
                ShowIfNeeded();
                return;
            }

            panel.SetActive(false);
        }

        public bool ShowIfNeeded()
        {
            if (panel == null)
            {
                Debug.LogError("[IfOnly] ContentAdvisoryModal is missing its panel reference.");
                return false;
            }

            var shouldShow = PlayerPrefs.GetInt(SeenKey, 0) == 0;
            panel.SetActive(shouldShow);
            return shouldShow;
        }

        public void Accept()
        {
            PlayerPrefs.SetInt(SeenKey, 1);
            panel.SetActive(false);
        }

        public void ResetSeen()
        {
            PlayerPrefs.DeleteKey(SeenKey);
            panel.SetActive(true);
        }
    }
}
