using SixLetterWordChallenge.Domain.Entities;

namespace SixLetterWordChallenge.Application.Services.WordsCombinator
{
    public class WordsCombinatorService() : IWordsCombinatorService
    {
        Dictionary<string, List<string>> _combinations = new();

        private int _targetWordSize = 6;
        private List<Word> _targetWords = new();
        private List<Word> _wordFragments = new();

        public Dictionary<string, IEnumerable<string>> GetWordAndFragmentCombinations(IEnumerable<Word> words, int targetWordSize)
        {
            if (!words.Any()) return new();

            _targetWordSize = targetWordSize;

            var wordList = words.DistinctBy(e => e.Value).ToList();

            _targetWords = wordList.Where(w => w.Value.Length == targetWordSize).ToList();
            _wordFragments = wordList.Where(w => w.Value.Length < targetWordSize).ToList();
            _combinations = _targetWords.ToDictionary(w => w.Value, _ => new List<string>());

            foreach (Word startingFragment in _wordFragments) 
            {
                var relatedSixLetterWords = _targetWords.Where(e => e.Value.StartsWith(startingFragment.Value));
                foreach(var sixLetterWord in relatedSixLetterWords)
                {
                    AddPossibleCombinations(startingFragment, sixLetterWord);
                }
            }

            return _combinations.ToDictionary(kvp => kvp.Key, kvp => (IEnumerable<string>)kvp.Value);
        }

        private void AddPossibleCombinations(Word startingFragment, Word sixLetterWord)
        {
            List<List<Word>> allCombinations = new();
            GetRelatedWords(sixLetterWord, startingFragment.Value, allCombinations);

            var result = allCombinations.Select(e => string.Join('+', [startingFragment.Value, ..e.Select(w => w.Value)]));
            _combinations[sixLetterWord.Value].AddRange(result);
        }

        private void GetRelatedWords(Word sixLetterWord, string fragmentsValue, List<List<Word>> allCombinations, List<Word>? combinations = null)
        {
            var sixLetterWordSubstring = sixLetterWord.Value[fragmentsValue.Length..];
            var startingFragments = GetFragmentsIncludedInSubstring(sixLetterWordSubstring, fragmentsValue.Length);

            combinations ??= new List<Word>();

            foreach (var startingFragment in startingFragments)
            {
                combinations.Add(startingFragment);

                var newFragmentsValue = fragmentsValue + startingFragment.Value;

                if (sixLetterWord.Value.Equals(newFragmentsValue))
                {
                    allCombinations.Add(combinations.ToList());
                }
                else if (sixLetterWord.Value.StartsWith(newFragmentsValue))
                {
                    sixLetterWordSubstring = sixLetterWord.Value[newFragmentsValue.Length..];
                    var possibleCombines = GetFragmentsIncludedInSubstring(sixLetterWordSubstring, newFragmentsValue.Length);

                    GetRelatedWords(sixLetterWord, newFragmentsValue, allCombinations, combinations);
                }

                combinations.RemoveAt(combinations.Count - 1);
            }
        }

        private List<Word> GetFragmentsIncludedInSubstring(string substring, int currentLength)
            => _wordFragments.Where(e => (e.Length + currentLength) <= _targetWordSize && substring.StartsWith(e.Value)).ToList();
    }
}
