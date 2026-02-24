using SixLetterWordChallenge.Application.Common.Interfaces;

namespace SixLetterWordChallenge.Infrastructure.FileSystem
{
    public class StreamReader : IContentReader
    {
        public Task<string> ReadAllContent(string path)
        {
            throw new NotImplementedException();
        }
    }
}
