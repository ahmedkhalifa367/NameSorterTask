using NameSorterAssessment.Models;

namespace NameSorterAssessment.Interfaces
{
    public interface INameSorter
    {
        IEnumerable<Person> sort(IEnumerable<Person> people);
    }
}
