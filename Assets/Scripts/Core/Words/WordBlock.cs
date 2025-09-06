namespace PTP.Core
{
    public sealed class WordBlock
    {
        public readonly string Data;

        public int Length => Data.Length;

        public char this[int index] => Data[index];

        public WordBlock(string data)
        {
            Data = data;
        }
    }
}