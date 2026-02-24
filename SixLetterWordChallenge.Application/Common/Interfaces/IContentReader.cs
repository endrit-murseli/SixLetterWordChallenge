namespace SixLetterWordChallenge.Application.Common.Interfaces
{
    public interface IContentReader
    {
        Task<string> ReadAllContent(string path);
    }
}
