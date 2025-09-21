using NameSorterAssessment.Interfaces;
using NameSorterAssessment.Services;

namespace NameSorterAssessment
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            try
            {
                var executableDir = AppDomain.CurrentDomain.BaseDirectory;
                var projectRoot = Path.GetFullPath(Path.Combine(executableDir, "..", "..", "..", ".."));

                var inputDir = Path.Combine(projectRoot, "InputFile");
                var inputFilePath = Path.Combine(inputDir, "unsorted-names-list.txt");
                var outputFilePath = "sorted-names-list.txt";

                IFileOperations fileService = new FileOperationsService();
                INameSorter nameSorter = new NameSorterService();

                if (!fileService.fileExists(inputFilePath))
                {
                    Console.WriteLine($"Error: File '{inputFilePath}' not found.");
                    return 1;
                }

                Console.WriteLine($"Reading names from: {inputFilePath}");

                var lines = await fileService.readAllLinesAsync(inputFilePath);
                var people = ((NameSorterService)nameSorter).parseNamesFromLines(lines, out var invalidNames);
                var sortedPeople = nameSorter.sort(people);
                var sortedNames = ((NameSorterService)nameSorter).convertPeopleToStrings(sortedPeople);

                Console.WriteLine($"\nSorted names:");
                foreach (var name in sortedNames)
                {
                    Console.WriteLine(name);
                }

                await fileService.writeAllLinesAsync(outputFilePath, sortedNames);
                Console.WriteLine($"\nSorted names written to: {outputFilePath}");

                if (invalidNames.Any())
                {
                    var invalidFilePath = "invalid-names-list.txt";
                    await fileService.writeAllLinesAsync(invalidFilePath, invalidNames);
                    Console.WriteLine($"Invalid names written to: {invalidFilePath}");
                    Console.WriteLine($"Found {invalidNames.Count} invalid names that were skipped.");
                }

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return 1;
            }
        }
    }
}
