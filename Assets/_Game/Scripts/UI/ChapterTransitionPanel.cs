using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class ChapterTransitionPanel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text titleText;
        [SerializeField] private float holdSeconds = 1.2f;

        public void Play(string title)
        {
            StopAllCoroutines();
            StartCoroutine(PlayRoutine(title));
        }

        private IEnumerator PlayRoutine(string title)
        {
            titleText.text = title;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            yield return new WaitForSeconds(holdSeconds);
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
