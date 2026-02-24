using Microsoft.Extensions.DependencyInjection;
using SixLetterWordChallenge.Application.Services.FileContentParser;
using SixLetterWordChallenge.Application.Services.TextFileParser;
using SixLetterWordChallenge.Application.Services.WordsCombinator;

namespace SixLetterWordChallenge.Application
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services.AddScoped<IWordsParserService, WordsParserService>()
                            .AddScoped<IWordsCombinatorService, WordsCombinatorService>();
        }
    }
}
