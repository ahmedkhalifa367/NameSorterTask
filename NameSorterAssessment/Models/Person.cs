namespace NameSorterAssessment.Models
{
    public class Person : IComparable<Person>
    {
        public string[] GivenNames { get; private set; }

        public string LastName { get; private set; }

        public string FullName => $"{string.Join(" ", GivenNames)} {LastName}";

        public Person(string[] names)
        {
            var trimmedNames = names.Select(name => name.Trim()).ToArray();
            GivenNames = trimmedNames.Take(trimmedNames.Length - 1).ToArray();
            LastName = trimmedNames.Last();
        }

        public int CompareTo(Person? other)
        {
            if (other == null) return 1;

            int lastNameComparison = string.Compare(LastName, other.LastName, StringComparison.OrdinalIgnoreCase);
            if (lastNameComparison != 0)
                return lastNameComparison;

            int maxGivenNames = Math.Max(GivenNames.Length, other.GivenNames.Length);

            for (int i = 0; i < maxGivenNames; i++)
            {
                string thisGivenName = i < GivenNames.Length ? GivenNames[i] : string.Empty;
                string otherGivenName = i < other.GivenNames.Length ? other.GivenNames[i] : string.Empty;

                int givenNameComparison = string.Compare(thisGivenName, otherGivenName, StringComparison.OrdinalIgnoreCase);
                if (givenNameComparison != 0)
                    return givenNameComparison;
            }

            return 0;
        }

        public override string ToString() => FullName;
    }
}