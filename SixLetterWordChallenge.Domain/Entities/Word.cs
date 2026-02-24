namespace SixLetterWordChallenge.Domain.Entities
{
    public class Word
    {
        public Word (string value, int lineNumber)
        {
            Value = value;
            LineNumber = lineNumber;
        }

        public int LineNumber { get; set; }
        public string Value { get; set; }

        public int Length => Value.Length;
    }
}
