using TMPro;
using UnityEngine;

namespace PTP.MatchWordBlocks.UI
{
    [RequireComponent(typeof(GameWordScaler))]
    internal sealed class GameWordView : MonoBehaviour
    {
        [Header("Properties")]
        [SerializeField]
        private GameWordScaler _gameWordScaler;

        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private bool _insertMonoSpaceTag;

        [Header("Debug")]
        [SerializeField]
        private string _debugString = string.Empty;

        public void SetWord(string word)
        {
            _gameWordScaler.SetCharacterCount(word.Length);
            _text.fontSize = _gameWordScaler.CharacterSize;
            _text.text = GetResultString(word);
        }

        private string GetResultString(string input)
            => _insertMonoSpaceTag ? $"<mspace={_gameWordScaler.CharacterSize}>{input}</mspace>" : input;

#if UNITY_EDITOR
        private void Reset()
        {
            _gameWordScaler = GetComponent<GameWordScaler>();
            _text = GetComponentInChildren<TMP_Text>();
        }

        private void OnValidate()
        {
            SetWord(_debugString);
        }
#endif
    }
}