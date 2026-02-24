using Microsoft.Extensions.DependencyInjection;
using SixLetterWordChallenge.Application.Common.Interfaces;
using SixLetterWordChallenge.Infrastructure.FileSystem;

namespace SixLetterWordChallenge.Infrastructure
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            return services.AddScoped<IContentReader, FileReader>();
        }
    }
}
