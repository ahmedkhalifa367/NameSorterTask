using NameSorterAssessment.Models;
using NameSorterAssessment.Services;

namespace NameSorterAssessment.Tests
{
    public class NameSorterServiceTests
    {
        private readonly NameSorterService _service = new NameSorterService();

        [Fact]
        public void Sort_WithValidPeople_ReturnsSortedPeople()
        {
            var people = new List<Person>
            {
                new Person(new[] { "John", "Smith" }),
                new Person(new[] { "Jane", "Adams" }),
                new Person(new[] { "Bob", "Smith" })
            };

            var result = _service.sort(people).ToList();

            Assert.Equal("Jane Adams", result[0].ToString());
            Assert.Equal("Bob Smith", result[1].ToString());
            Assert.Equal("John Smith", result[2].ToString());
        }

        [Fact]
        public void ParseNamesFromLines_WithValidNames_ReturnsPeopleAndEmptyInvalidList()
        {
            var lines = new[] { "John Smith", "Jane Adams", "Bob Michael Smith" };

            var people = _service.parseNamesFromLines(lines, out var invalidNames).ToList();

            Assert.Equal(3, people.Count);
            Assert.Empty(invalidNames);
            Assert.Equal("John Smith", people[0].ToString());
            Assert.Equal("Jane Adams", people[1].ToString());
            Assert.Equal("Bob Michael Smith", people[2].ToString());
        }

        [Fact]
        public void ParseNamesFromLines_WithInvalidNames_ReturnsValidPeopleAndInvalidNames()
        {
            var lines = new[] { "John Smith", "Invalid", "Jane Adams", "" };

            var people = _service.parseNamesFromLines(lines, out var invalidNames).ToList();

            Assert.Equal(2, people.Count);
            Assert.Single(invalidNames);
            Assert.Contains("Invalid", invalidNames);
        }

        [Fact]
        public void ConvertPeopleToStrings_WithValidPeople_ReturnsStringList()
        {
            var people = new List<Person>
            {
                new Person(new[] { "John", "Smith" }),
                new Person(new[] { "Jane", "Adams" })
            };

            var result = _service.convertPeopleToStrings(people).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("John Smith", result[0]);
            Assert.Equal("Jane Adams", result[1]);
        }
    }
}
