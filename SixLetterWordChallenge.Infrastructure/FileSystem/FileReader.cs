using SixLetterWordChallenge.Application.Common.Interfaces;

namespace SixLetterWordChallenge.Infrastructure.FileSystem
{
    public class FileReader : IContentReader
    {
        public Task<string> ReadAllContent(string path)
        {
            return File.ReadAllTextAsync(path);
        }
    }
}
