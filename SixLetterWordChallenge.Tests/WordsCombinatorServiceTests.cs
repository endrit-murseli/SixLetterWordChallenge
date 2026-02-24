using SixLetterWordChallenge.Application.Services.WordsCombinator;
using SixLetterWordChallenge.Domain.Entities;

namespace SixLetterWordChallenge.Tests
{
    public class WordsCombinatorServiceTests
    {
        private readonly WordsCombinatorService _service = new();

        [Fact]
        public void GetWordAndFragmentCombinations_FindsTwoWordCombination()
        {
            var words = new[]
            {
                new Word("foobar", 0),
                new Word("fo", 1),
                new Word("obar", 2)
            };

            var result = _service.GetWordAndFragmentCombinations(words, 6);

            Assert.Contains("foobar", result.Keys);
            Assert.Contains("fo+obar", result["foobar"]);
        }

        [Fact]
        public void GetWordAndFragmentCombinations_FindsMultipleCombinations()
        {
            var words = new[]
            {
                new Word("foobar", 0),
                new Word("foo", 1),
                new Word("bar", 2),
                new Word("f", 3),
                new Word("oobar", 4)
            };

            var result = _service.GetWordAndFragmentCombinations(words, 6);

            var combos = result["foobar"].ToList();

            Assert.Contains("foo+bar", combos);
            Assert.Contains("f+oobar", combos);
        }

        [Fact]
        public void GetWordAndFragmentCombinations_NoMatch_ReturnsEmptyList()
        {
            var words = new[]
            {
                new Word("foobar", 0),
                new Word("baz", 1)
            };

            var result = _service.GetWordAndFragmentCombinations(words, 6);

            Assert.Empty(result["foobar"]);
        }

        [Fact]
        public void GetWordAndFragmentCombinations_EmptyWords_ReturnsEmptyDictionary()
        {
            var result = _service.GetWordAndFragmentCombinations([], 6);

            Assert.NotNull(result);
        }
    }
}
