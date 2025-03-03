namespace G16_11022025
{
    internal class Program
    {
        static void Main()
        {
            Person person1 = new Person(1, "John", "Doe", new DateTime(2000, 1, 1), GenderType.Male);
            Person person2 = new Person(2, "Jane", "Doe", new DateTime(2000, 1, 1), GenderType.Female);
            Person person3 = new Person(3, "Alice", "Doe", new DateTime(2000, 1, 1), GenderType.Female);
            Person person4 = new Person(1, "Bob", "Doe", new DateTime(2000, 1, 1), GenderType.Male);

            PersonList personList = new PersonList();
            personList.Add(person1);
            personList.Add(person2);
            personList.Add(person3);
            (personList as List<Person>).Add(person4);
            //personList[0] = person4;
            //PersonList.SaveToTextFile("H:\\persons.txt", personList);

            List<Person> list = new PersonList();
            list.Add(person1);
            list.Add(person1);

            personList = (PersonList)list;

            foreach (Person person in personList)
            {
                Console.WriteLine(person);
            }
        }
    }
}
