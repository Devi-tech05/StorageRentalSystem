namespace G16_11022025
{
    public class Person
    {
        public Person(int id, string firstName, string lastName, DateTime birthDate, GenderType gender)
        {
            Id = id;
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            BirthDate = birthDate;
            Gender = gender;
        }

        public int Id { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public DateTime BirthDate { get; }
        public GenderType Gender { get; }

        public override string ToString()
        {
            return $"{Id}: {FirstName}, {LastName}, {BirthDate:yyyy-MM-dd}, {Gender}";
        }
    }

    public enum GenderType : byte
    {
        Male = 0,
        Female = 1
    }
}
