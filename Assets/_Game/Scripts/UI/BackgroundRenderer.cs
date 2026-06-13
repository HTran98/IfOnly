using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class BackgroundRenderer : MonoBehaviour
    {
        [System.Serializable]
        public class BackgroundEntry
        {
            public string id;
            public Sprite sprite;
        }

        [SerializeField] private Image frontImage;
        [SerializeField] private Image backImage;
        [SerializeField] private float fadeDuration = 0.35f;
        [SerializeField] private List<BackgroundEntry> backgrounds = new();

        private Coroutine fadeRoutine;

        public void Show(string backgroundId)
        {
            var sprite = backgrounds.Find(entry => entry.id == backgroundId)?.sprite;
            if (sprite == null)
            {
                return;
            }

            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
            }

            fadeRoutine = StartCoroutine(FadeTo(sprite));
        }

        private IEnumerator FadeTo(Sprite sprite)
        {
            backImage.sprite = sprite;
            backImage.color = Color.white;
            frontImage.color = new Color(1f, 1f, 1f, 0f);
            frontImage.sprite = sprite;

            var elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                var alpha = Mathf.Clamp01(elapsed / fadeDuration);
                frontImage.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }

            backImage.sprite = sprite;
            frontImage.color = new Color(1f, 1f, 1f, 0f);
        }
    }
}
