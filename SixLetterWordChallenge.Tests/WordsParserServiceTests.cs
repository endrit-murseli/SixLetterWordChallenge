using SixLetterWordChallenge.Application.Services.TextFileParser;

namespace SixLetterWordChallenge.Tests
{
    public class WordsParserServiceTests
    {
        private readonly WordsParserService _service = new();

        [Fact]
        public void ParseWordsFromContent_NullInput_ReturnsEmpty()
        {
            var result = _service.ParseWordsFromContent(null);

            Assert.Empty(result);
        }

        [Fact]
        public void ParseWordsFromContent_EmptyInput_ReturnsEmpty()
        {
            var result = _service.ParseWordsFromContent("");

            Assert.Empty(result);
        }

        [Fact]
        public void ParseWordsFromContent_ValidLines_ParsesCorrectly()
        {
            var input = "foo\nbar\nfoobar";

            var result = _service.ParseWordsFromContent(input).ToList();

            Assert.Equal(3, result.Count);
            Assert.Equal("foo", result[0].Value);
            Assert.Equal("bar", result[1].Value);
            Assert.Equal("foobar", result[2].Value);
        }

        [Fact]
        public void ParseWordsFromContent_IgnoresEmptyLines()
        {
            var input = "foo\n\n\n\nbar\n\n";

            var result = _service.ParseWordsFromContent(input).ToList();

            Assert.Equal(2, result.Count);
        }
    }
}
