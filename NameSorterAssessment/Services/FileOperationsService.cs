using NameSorterAssessment.Interfaces;

namespace NameSorterAssessment.Services
{
    public class FileOperationsService : IFileOperations
    {
        public async Task<IEnumerable<string>> readAllLinesAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            try
            {
                var lines = await File.ReadAllLinesAsync(filePath);
                return lines.Where(line => !string.IsNullOrWhiteSpace(line));
            }
            catch
            {
                throw new Exception($"Something went wrong reading file: {filePath}. Please try again.");
            }
        }

        public async Task writeAllLinesAsync(string filePath, IEnumerable<string> lines)
        {
            try
            {
                var linesArray = lines.ToArray();
                await File.WriteAllLinesAsync(filePath, linesArray);
            }
            catch
            {
                throw new Exception($"Something went wrong writing file: {filePath}. Please try again.");
            }
        }

        public bool fileExists(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            return File.Exists(filePath);
        }
    }
}
