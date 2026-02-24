using SixLetterWordChallenge.Domain.Entities;

namespace SixLetterWordChallenge.Application.Services.FileContentParser
{
    public interface IWordsParserService
    {
        public IEnumerable<Word> ParseWordsFromContent(string textFileContent);
    }
}
