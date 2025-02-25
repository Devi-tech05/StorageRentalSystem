namespace G16_11022025
{
    //ToDo: დავრწმუნდეთ, რომ ამ სიაში არ მოხვდეს ორი ერთიდაიგივე Id-ით პიროვნება.
    //ToDo: დავწეროთ ჩაწერის და წაკითხვის ფუნქციები.
    public class PersonList : List<Person>
    {
        public new void InsertRange(int index, IEnumerable<Person> items)
        {
            PersonList list = new();
            for (int i = 0; i < Count; i++)
            {
                list.Add(this[i]);
            }

            foreach (Person item in items)
            {
                list.Insert(index, item);
                index++;
            }

            Clear();

            foreach (Person item in list)
            {
                Add(item);
            }
        }

        public new void AddRange(IEnumerable<Person> items)
        {
            InsertRange(0, items);
        }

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

            using StreamWriter writer = new(filePath);
            foreach (Person person in personList)
            {
                writer.WriteLine($"{person.Id};{person.FirstName};{person.LastName};{person.BirthDate:yyyy-MM-dd};{(byte)person.Gender}");
            }
        }

        public static IEnumerable<Person> LoadFromTextFile(string filePath)
        {
            if (filePath == null) throw new ArgumentNullException(nameof(filePath));
            if (!File.Exists(filePath)) throw new FileNotFoundException("File not found.", filePath);

            List<Person> personList = new();
            HashSet<int> idSet = new();
            using StreamReader reader = new(filePath);

            while (!reader.EndOfStream)
            {
                string[] parts = reader.ReadLine()!.Split(';');
                int id = int.Parse(parts[0]);
                if (!idSet.Add(id))
                {
                    throw new ArgumentException($"Person with the ID {id} already exists.");
                }
                personList.Add(new Person(
                    id,
                    parts[1],
                    parts[2],
                    DateTime.Parse(parts[3]),
                    (GenderType)byte.Parse(parts[4])));
            }
            return personList;
        }

        public static void SaveToBinaryFile(string filePath, PersonList personList)
        {
            if (filePath == null) throw new ArgumentNullException(nameof(filePath));
            if (personList == null) throw new ArgumentNullException(nameof(personList));

            using BinaryWriter writer = new(new FileStream(filePath, FileMode.Create));
            foreach (Person person in personList)
            {
                writer.Write(person.Id);
                writer.Write(person.FirstName);
                writer.Write(person.LastName);
                writer.Write(person.BirthDate.ToBinary());
                writer.Write((byte)person.Gender);
            }
        }

        //ToDo: use yield return.
        public static PersonList LoadFromBinaryFile(string filePath)
        {
            if (filePath == null) throw new ArgumentNullException(nameof(filePath));
            if (!File.Exists(filePath)) throw new FileNotFoundException("File not found.", filePath);

            PersonList personList = new();
            HashSet<int> idSet = new();
            using BinaryReader reader = new(new FileStream(filePath, FileMode.Open));
            while (reader.PeekChar() != -1)
            {
                int id = reader.ReadInt32();
                if (!idSet.Add(id))
                {
                    throw new ArgumentException($"Person with the ID {id} already exists.");
                }
                personList.Add(new Person(
                    id,
                    reader.ReadString(),
                    reader.ReadString(),
                    DateTime.FromBinary(reader.ReadInt64()),
                    (GenderType)reader.ReadByte()));
            }
            return personList;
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
