using Microsoft.Extensions.Options;
using SixLetterWordChallenge.Application.Common.Interfaces;
using SixLetterWordChallenge.Application.Services.FileContentParser;
using SixLetterWordChallenge.Application.Services.WordsCombinator;
using SixLetterWordChallenge.ConsoleApp.Interfaces;
using SixLetterWordChallenge.ConsoleApp.Options;

namespace SixLetterWordChallenge.ConsoleApp
{
    public class ConsoleWordsProcessor(IOptions<WordChallengeOptions> options, IContentReader contentReader, IWordsParserService fileParser, IWordsCombinatorService wordsCombinator) : IConsoleWordsProcessor
    {
        WordChallengeOptions _options = options.Value;

        public async Task ProcessWords()
        {
            var targetWordSize = AskConfig();
            var filePath = _options.InputFilePath;

            if (!string.IsNullOrWhiteSpace(_options.InputFilePath))
            {
                filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt");
            }

            var fileContent = await contentReader.ReadAllContent(_options.InputFilePath);
            var words = fileParser.ParseWordsFromContent(fileContent);

            var sixLetterWordsWithFragments = wordsCombinator.GetWordAndFragmentCombinations(words, targetWordSize)
                                                             .OrderBy(e => e.Key);

            foreach (var sixLetterWordWithFragments in sixLetterWordsWithFragments)
            {
                foreach (var fragments in sixLetterWordWithFragments.Value.Order())
                {
                    Console.Write($"{fragments}=");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(sixLetterWordWithFragments.Key);
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }

        int AskConfig()
        {
            int targetWordSize = _options.TargetWordSize;

            while (true)
            {
                Console.WriteLine(
                    $"The wordsize is set to {targetWordSize}. " +
                    "Provide a new number to change the size or press Enter to continue:");

                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) break;

                if (int.TryParse(input, out var newSize) && newSize > 0)
                {
                    targetWordSize = newSize;
                    break;
                }

                // Invalid input
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid input. Please enter a valid positive number or press Enter to continue.");
                Console.ResetColor();
            }

            // Inform about source
            Console.WriteLine(
                "The source from where the content is read is defined in the appsettings.\n" +
                "If you want to change the source please do so in the appsettings.\n" +
                "Press Enter to continue.");

            Console.ReadLine();

            return targetWordSize;
        }
    }
}
