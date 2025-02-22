namespace G16_11022025
{
    //ToDo: დავრწმუნდეთ, რომ ამ სიაში არ მოხვდეს ორი ერთიდაიგივე Id-ით პიროვნება.
    //ToDo: დავწეროთ ჩაწერის და წაკითხვის ფუნქციები.
    public class PersonList : List<Person>
    {
        public new void Add(Person item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            ValidateId(item);
            base.Add(item);
        }

        public new void Insert(int index, Person item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            ValidateId(item);
            base.Insert(index, item);
        }

        public new Person this[int index]
        {
            get => base[index];
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value));
                if (value.Id != this[index].Id)
                {
                    ValidateId(value);
                }
                base[index] = value;
            }
        }

        public static void SaveToTextFile(string filePath, IEnumerable<Person> personList)
        {
            if (filePath == null) throw new ArgumentNullException(nameof(filePath));
            if (personList == null) throw new ArgumentNullException(nameof(personList));

            using StreamWriter writer = new StreamWriter(filePath);
            foreach (Person person in personList)
            {
                writer.WriteLine($"{person.Id};{person.FirstName};{person.LastName};{person.BirthDate:yyyy-MM-dd};{(byte)person.Gender}");
            }
        }

        public static IEnumerable<Person> LoadFromTextFile(string filePath)
        {
            if (filePath == null) throw new ArgumentNullException(nameof(filePath));
            if (!File.Exists(filePath)) throw new FileNotFoundException("File not found.", filePath);
            List<Person> personList = new List<Person>();
            using StreamReader reader = new StreamReader(filePath);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(';');
                //...
            }
            return personList;
        }

        public static void SaveToBinaryFile(string filePath, PersonList personList)
        {
            throw new NotImplementedException();
        }

        public static PersonList LoadFromBinaryFile(string filePath)
        {
            throw new NotImplementedException();
        }

        private void ValidateId(Person item)
        {
            foreach (Person person in this)
            {
                if (person.Id == item.Id)
                {
                    throw new ArgumentException("Person with the same ID already exists.");
                }
            }
        }
    }
}
