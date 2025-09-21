using NameSorterAssessment.Models;

namespace NameSorterAssessment.Tests
{
    public class PersonTests
    {
        [Fact]
        public void Person_Constructor_WithValidNames_CreatesPersonCorrectly()
        {
            var names = new[] { "John", "Michael", "Smith" };
            var person = new Person(names);

            Assert.Equal(new[] { "John", "Michael" }, person.GivenNames);
            Assert.Equal("Smith", person.LastName);
            Assert.Equal("John Michael Smith", person.FullName);
        }

        [Fact]
        public void Person_Constructor_WithSingleGivenName_CreatesPersonCorrectly()
        {
            var names = new[] { "John", "Smith" };
            var person = new Person(names);

            Assert.Equal(new[] { "John" }, person.GivenNames);
            Assert.Equal("Smith", person.LastName);
            Assert.Equal("John Smith", person.FullName);
        }

        [Fact]
        public void Person_CompareTo_WithDifferentLastNames_SortsByLastName()
        {
            var person1 = new Person(new[] { "John", "Smith" });
            var person2 = new Person(new[] { "Jane", "Adams" });

            Assert.True(person1.CompareTo(person2) > 0);
            Assert.True(person2.CompareTo(person1) < 0);
        }

        [Fact]
        public void Person_CompareTo_WithSameLastName_SortsByGivenNames()
        {
            var person1 = new Person(new[] { "John", "Smith" });
            var person2 = new Person(new[] { "Jane", "Smith" });

            Assert.True(person1.CompareTo(person2) > 0);
            Assert.True(person2.CompareTo(person1) < 0);
        }

        [Fact]
        public void Person_CompareTo_WithSameNames_ReturnsZero()
        {
            var person1 = new Person(new[] { "John", "Smith" });
            var person2 = new Person(new[] { "John", "Smith" });

            Assert.Equal(0, person1.CompareTo(person2));
        }

        [Fact]
        public void Person_CompareTo_WithDifferentGivenNameCounts_SortsCorrectly()
        {
            var person1 = new Person(new[] { "John", "Smith" });
            var person2 = new Person(new[] { "John", "Michael", "Smith" });

            Assert.True(person1.CompareTo(person2) < 0);
            Assert.True(person2.CompareTo(person1) > 0);
        }

        [Fact]
        public void Person_ToString_ReturnsFullName()
        {
            var person = new Person(new[] { "John", "Michael", "Smith" });
            Assert.Equal("John Michael Smith", person.ToString());
        }
    }
}
