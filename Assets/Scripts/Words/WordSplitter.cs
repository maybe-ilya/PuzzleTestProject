using System;
using System.Collections.Generic;
using System.Linq;
using PTP.Core;
using Random = System.Random;

namespace PTP.Words
{
    public sealed class WordSplitter : IWordSplitter
    {
        private readonly IWordSplitterSettings _settings;

        public IWordSplitterSettings Settings => _settings;

        public WordSplitter(IWordSplitterSettings settings)
        {
            _settings = settings;
        }

        public WordBlock[] SplitWords(string[] words)
        {
            var result = new List<WordBlock>();

            int GetRandomBlockSize(Random random, int remainder)
            {
                var minBlockSize = _settings.MinWordBlockSize;
                var maxBlockSize = _settings.MaxWordBlockSize;

                int returnValue = 0;
                bool returnValueFound = false;

                do
                {
                    returnValue = random.Next(minBlockSize, Math.Min(maxBlockSize, remainder) + 1);
                    var potentialRemainder = remainder - returnValue;

                    returnValueFound = potentialRemainder == 0 || potentialRemainder >= minBlockSize;
                } while (!returnValueFound);

                return returnValue;
            }

            foreach (var word in words)
            {
                var length = word.Length;
                var index = 0;
                var randomizer = new Random();

                while (index < length)
                {
                    var remainingCharacters = length - index;
                    var blockSize = GetRandomBlockSize(randomizer, remainingCharacters);
                    result.Add(new WordBlock(word.Substring(index, blockSize).ToUpper()));

                    index += blockSize;
                }
            }

            return result.OrderBy(_ => new Random().Next()).ToArray();
        }
    }
}