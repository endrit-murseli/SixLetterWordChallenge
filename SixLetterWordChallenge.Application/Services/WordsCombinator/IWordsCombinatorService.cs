using SixLetterWordChallenge.Domain.Entities;

namespace SixLetterWordChallenge.Application.Services.WordsCombinator
{
    public interface IWordsCombinatorService
    {
        public Dictionary<string, IEnumerable<string>> GetWordAndFragmentCombinations(IEnumerable<Word> words, int targetWordSize);
    }
}
