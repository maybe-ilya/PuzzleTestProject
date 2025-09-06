using UnityEngine;

namespace PTP.MatchWordBlocks.UI
{
    [RequireComponent(typeof(RectTransform))]
    internal sealed class GameWordScaler : MonoBehaviour
    {
        [SerializeField]
        [Min(1.0f)]
        private float _characterSize = 1.0f;

        [SerializeField]
        [Min(1)]
        private int _characterCount = 1;

        public float CharacterSize => _characterSize;

        public int CharacterCount => _characterCount;

        private RectTransform rectTransform => transform as RectTransform;

        public void SetCharacterCount(int newCharacterCount)
        {
            _characterCount = newCharacterCount;
            UpdateObjectSize();
        }

        private void UpdateObjectSize()
        {
            rectTransform.sizeDelta = new Vector2(_characterSize * _characterCount, _characterSize);
        }

#if UNITY_EDITOR
        private void Reset()
        {
            UpdateObjectSize();
        }

        private void OnValidate()
        {
            UpdateObjectSize();
        }
#endif
    }
}