using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class SubtleBackgroundMotion : MonoBehaviour
    {
        [SerializeField] private float scale = 1.035f;
        [SerializeField] private Vector2 amplitude = new Vector2(10f, 16f);
        [SerializeField] private Vector2 speed = new Vector2(0.07f, 0.05f);

        private readonly List<RectTransform> targets = new();
        private readonly List<Vector2> basePositions = new();

        private void Awake()
        {
            var images = GetComponentsInChildren<Image>(true);
            foreach (var image in images)
            {
                if (image.transform == transform)
                {
                    continue;
                }

                var rect = image.rectTransform;
                targets.Add(rect);
                basePositions.Add(rect.anchoredPosition);
                rect.localScale = Vector3.one * scale;
            }
        }

        private void Update()
        {
            var time = Time.unscaledTime;
            var offset = new Vector2(
                Mathf.Sin(time * speed.x) * amplitude.x,
                Mathf.Cos(time * speed.y) * amplitude.y);

            for (var i = 0; i < targets.Count; i++)
            {
                targets[i].anchoredPosition = basePositions[i] + offset;
            }
        }
    }
}
