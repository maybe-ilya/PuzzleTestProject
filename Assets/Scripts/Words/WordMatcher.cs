using System;
using System.Text;
using PTP.Core;

namespace PTP.Words
{
    public sealed class WordMatcher : IWordMatcher
    {
        private const char EMPTY_CHAR = ' ';

        private readonly IWordMatcherSettings _settings;
        private readonly StringBuilder[] _wordsToMatch;
        private readonly StringBuilder[] _matchedWords;

        public IWordMatcherSettings Settings => _settings;

        public WordMatcher(IWordMatcherSettings settings)
        {
            _settings = settings;

            _wordsToMatch = new StringBuilder[_settings.StageWordCount];
            _matchedWords = new StringBuilder[_settings.StageWordCount];

            for (var i = 0; i < _settings.StageWordCount; i++)
            {
                _wordsToMatch[i] = new StringBuilder();
                _matchedWords[i] = new StringBuilder();
            }

            ClearMatchedWords();
        }

        public void SetWordsToMatch(string[] words)
        {
            for (var i = 0; i < words.Length; i++)
            {
                _wordsToMatch[i].Clear();
                _wordsToMatch[i].Insert(0, words[i].ToUpper());

                _matchedWords[i].Clear();
                _matchedWords[i].Append(EMPTY_CHAR, words[i].Length);
            }
        }

        public bool CanPlaceWordBlock(WordBlock block, int wordIndex, int position)
        {
            if (wordIndex < 0 || wordIndex >= _matchedWords.Length)
            {
                return false;
            }

            var matchedWord = _matchedWords[wordIndex];

            for (var i = position; i < position + block.Length; i++)
            {
                if (matchedWord[i] != EMPTY_CHAR)
                {
                    return false;
                }
            }

            return true;
        }

        public void PlaceWordBlock(WordBlock block, int wordIndex, int position)
        {
            if (wordIndex < 0 || wordIndex >= _matchedWords.Length)
            {
                return;
            }

            var matchedWord = _matchedWords[wordIndex];

            for (var i = 0; i < block.Length; i++)
            {
                matchedWord[position + i] = block[i];
            }
        }

        public void RemoveWordBlock(WordBlock block, int wordIndex, int position)
        {
            if (wordIndex < 0 || wordIndex >= _matchedWords.Length)
            {
                return;
            }

            var matchedWord = _matchedWords[wordIndex];

            for (var i = 0; i < block.Length; i++)
            {
                matchedWord[position + i] = EMPTY_CHAR;
            }
        }

        public bool AreAllWordsMatched()
        {
            foreach (var wordToMatch in _wordsToMatch)
            {
                if (!Array.Exists(_matchedWords, checkWord => checkWord.Equals(wordToMatch)))
                {
                    return false;
                }
            }

            return true;
        }

        public string[] GetMatchedWordsInOrder()
        {
            var result = new string[_matchedWords.Length];
            for (var i = 0; i < _matchedWords.Length; ++i)
            {
                result[i] = _matchedWords[i].ToString();
            }

            return result;
        }

        private void ClearMatchedWords()
        {
            foreach (var builder in _matchedWords)
            {
                builder.Clear();
                builder.Append(EMPTY_CHAR, _settings.StageWordCharacterCount);
            }
        }
    }
}