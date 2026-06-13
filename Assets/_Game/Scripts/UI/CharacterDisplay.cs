using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IfOnly.UI
{
    public class CharacterDisplay : MonoBehaviour
    {
        [System.Serializable]
        public class CharacterSpriteEntry
        {
            public string characterId;
            public string expression;
            public Sprite sprite;
        }

        [SerializeField] private Image characterImage;
        [SerializeField] private List<CharacterSpriteEntry> sprites = new();
        [SerializeField] private Vector2 minhPosition = new Vector2(-220f, 0f);
        [SerializeField] private Vector2 otherCharacterPosition = new Vector2(160f, 0f);

        private RectTransform characterRect;

        private void Awake()
        {
            characterRect = characterImage.rectTransform;
        }

        public void Show(string characterId, string expression)
        {
            if (string.IsNullOrWhiteSpace(characterId))
            {
                characterImage.enabled = false;
                return;
            }

            var sprite = sprites.Find(entry => entry.characterId == characterId && entry.expression == expression)?.sprite;
            characterImage.enabled = sprite != null;
            characterImage.sprite = sprite;

            if (sprite != null)
            {
                characterRect.anchoredPosition = characterId == "minh" ? minhPosition : otherCharacterPosition;
            }
        }
    }
}
