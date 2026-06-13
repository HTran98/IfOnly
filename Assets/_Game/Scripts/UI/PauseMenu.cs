using UnityEngine;
using UnityEngine.InputSystem;

namespace IfOnly.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Toggle();
            }
        }

        public void Toggle()
        {
            panel.SetActive(!panel.activeSelf);
            Time.timeScale = panel.activeSelf ? 0f : 1f;
        }

        public void Hide()
        {
            panel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
