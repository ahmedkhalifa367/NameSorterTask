using NameSorterAssessment.Interfaces;
using NameSorterAssessment.Models;

namespace NameSorterAssessment.Services
{
    public class NameSorterService : INameSorter
    {
        public IEnumerable<Person> sort(IEnumerable<Person> people)
        {
            if (people == null)
                throw new ArgumentNullException(nameof(people));

            return people.OrderBy(p => p);
        }

        public IEnumerable<Person> parseNamesFromLines(IEnumerable<string> lines, out List<string> invalidNames)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines));

            var people = new List<Person>();
            invalidNames = new List<string>();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var nameParts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (nameParts.Length < 2)
                {
                    invalidNames.Add(line);
                    continue;
                }

                try
                {
                    var person = new Person(nameParts);
                    people.Add(person);
                }
                catch
                {
                    invalidNames.Add(line);
                }
            }

            return people;
        }

        public IEnumerable<string> convertPeopleToStrings(IEnumerable<Person> people)
        {
            if (people == null)
                throw new ArgumentNullException(nameof(people));

            return people.Select(p => p.ToString());
        }
    }
}
