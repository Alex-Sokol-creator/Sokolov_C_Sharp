using Lesson_3_Структуры_и_классы.User;

namespace Lesson_3_Структуры_и_классы
{
    internal class Program
    {

        static void ChangeValue(Person p)
        {
            p.name = "John Doe";
        }

        static void ChangeValueType(ref int value)
        {
            value = 12;
        }

        static void ChangeRefValue(ref Person p)
        {
            p = new Person("John Doe", 5);
        }

        static void InitNumber(out int number)
        {
            number = 10;
        }
        static void InitPerson(out Person p)
        {
            p = new Person("John Doe", 5);
        }

        static void PrintNumbers(bool reverse, params int[] numbers)
        {
            int[] arr = reverse ? numbers.Reverse().ToArray() : numbers;

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }

        static void Main(string[] args)
        {
            //int number = 10;

            /*
            Date date = new Date();

            Date date2 = new Date(10, 11, 2000);

            date.day = 10;
            date.month = 11;
            date.year = 2000;

            date.PrintDate();

            User.User u = new User.User();

            u.PrintUserInfo();
            */

            /*
            User.User u = new User.User(
                "user123",
                "user123@gmail.com",
                new DateTime(),
                new DateTime(2000, 11, 10)
                );

            u.PrintUserInfo();

            // User.User.GetPlanet;
            */

            /*

            Person p = new Person("Anton Antonovych", 28);

            ChangeValue(p);

            Console.WriteLine(p.name);

            int value = 10;
            ChangeValueType(ref value);
            Console.WriteLine(value);

            ChangeRefValue(ref p);
            Console.WriteLine(p.name);
            Console.WriteLine(p.age);

            int number;
            InitNumber(out number);
            Console.WriteLine(number);

            Person p2;
            InitPerson(out p2);
            Console.WriteLine(p2.name);

            int? number = null;
            */

            Person p = new Person("John Doe", 25);

            p.Name = "Jason";
            Console.WriteLine(p.Age);


        }
    }
}
