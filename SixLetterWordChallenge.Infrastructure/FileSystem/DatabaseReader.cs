using SixLetterWordChallenge.Application.Common.Interfaces;

namespace SixLetterWordChallenge.Infrastructure.FileSystem
{
    public class DatabaseReader : IContentReader
    {
        public Task<string> ReadAllContent(string path)
        {
            throw new NotImplementedException();
        }
    }
}
