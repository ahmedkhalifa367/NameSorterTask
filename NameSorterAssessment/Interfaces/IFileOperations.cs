namespace NameSorterAssessment.Interfaces
{
    public interface IFileOperations
    {
        Task<IEnumerable<string>> readAllLinesAsync(string filePath);
        Task writeAllLinesAsync(string filePath, IEnumerable<string> lines);
        bool fileExists(string filePath);
    }
}
