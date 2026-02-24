using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SixLetterWordChallenge.Application;
using SixLetterWordChallenge.ConsoleApp;
using SixLetterWordChallenge.ConsoleApp.Interfaces;
using SixLetterWordChallenge.ConsoleApp.Options;
using SixLetterWordChallenge.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IConsoleWordsProcessor, ConsoleWordsProcessor>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.Configure<WordChallengeOptions>(builder.Configuration.GetSection("WordChallenge"));

var host = builder.Build();

var processor = host.Services.GetRequiredService<IConsoleWordsProcessor>();

await processor.ProcessWords();