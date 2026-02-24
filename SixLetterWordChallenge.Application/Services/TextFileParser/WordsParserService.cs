using SixLetterWordChallenge.Application.Services.FileContentParser;
using SixLetterWordChallenge.Domain.Entities;

namespace SixLetterWordChallenge.Application.Services.TextFileParser
{
    public class WordsParserService : IWordsParserService
    {
        public IEnumerable<Word> ParseWordsFromContent(string textFileContent)
        {
            if (string.IsNullOrWhiteSpace(textFileContent)) return [];

            var lines = textFileContent.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

            var result = new List<Word>(lines.Length);

            for(int i = 0;  i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                result.Add(new Word(lines[i].Trim(), i));
            }

            return result;
        }
    }
}
