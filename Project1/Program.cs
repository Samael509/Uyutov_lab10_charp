using System.Threading.Tasks;

namespace Project1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // задание 1
            var student = new { Name = "Ivan", Age = 21, Group = "CS" };

            Console.WriteLine($"Name: {student.Name}, Age: {student.Age}, Group: {student.Group}");

            var students = new[]
            {
                new { Name = "ivan", Age = 21, Group = "CS" },
                new { Name = "anny", Age = 22, Group = "Math" },
                new { Name = "petya", Age = 20, Group = "Physics" },
                new { Name = "masha", Age = 23, Group = "Chemistry" },
                new { Name = "serega", Age = 19, Group = "Biology" },
            };

            Console.WriteLine("Name\tAge\tGroup");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Name}\t{s.Age}\t{s.Group}");
            }

            // задание 2
            var num = Enumerable.Range(1, 20).ToList();

            var evenNum = num.FindAll(n => n % 2 == 0);
            var multiplesOfThree = num.FindAll(n => n % 3 == 0);

            Console.WriteLine("чётные числа: ");
            evenNum.ForEach(n => Console.WriteLine(n));

            Console.WriteLine("кратные 3: ");
            multiplesOfThree.ForEach(n => Console.WriteLine(n));

            // задание 3
            var printables = new List<IPrintable>
            {
                new Book {Name = "Left 4 Dead", Author = "Bill"},
                new Magazine {Name = "Tech Montly", IssueNum = 40}
            };
            foreach(var i in printables)
            {
                i.PrintInfo();
            }

            // задание 4
            string[] cities = { "Москва", "Лондон", "Питер", "Париж", "Волгоград", "Калуга"};
            var citiesStartingWithK = cities.Where(c => c.StartsWith("К")).ToList();
            var sortedByLength = cities.OrderBy(c => c.Length).ToList();
            var longCities = cities.Where(c => c.Length > 6).ToList();

            Console.WriteLine("города, первая буква которых 'к': ");
            citiesStartingWithK.ForEach(c => Console.WriteLine(c));

            Console.WriteLine("отсортированные по длине: ");
            sortedByLength.ForEach(c => Console.WriteLine(c));

            Console.WriteLine("города длинной более 6 символов");
            longCities.ForEach(c => Console.WriteLine(c));

            // задание 5
            Console.WriteLine("ждём данные....");
            var res = await GetDataAsync();
            Console.WriteLine("данные получены! результат: " + res);

            // задание 6
            var people = new List<IPerson>
            {
                new Student { Name = "Alex", Age = 21, Group = "CS" },
                new Student { Name = "Maria", Age = 19, Group = "Math" },
                new Teacher { Name = "Dr. Smith", Age = 45, Department = "computer science" },
                new Teacher { Name = "Prof. Johnson", Age = 50, Department = "math" }
            };

            var studentsOver20 = people.OfType<Student>().Where(s => s.Age > 20).ToList();
            var csTeachers = people.OfType<Teacher>().Where(t => t.Department == "somputer science").ToList();

            var loadedStudents = await LoadStudentAsync();

            people = people.OrderBy(p => p.Name).ToList();

            Console.WriteLine("студенты старше 20:");
            foreach (var s in studentsOver20)
                Console.WriteLine(s.GetDescription());

            Console.WriteLine("учителя из кафедры CS:");
            foreach (var t in csTeachers)
                Console.WriteLine(t.GetDescription());

            Console.WriteLine("загруженные студенты:");
            foreach (var s in loadedStudents)
                Console.WriteLine(s.GetDescription());
        }


        // для задания 3
        interface IPrintable
        {
            void PrintInfo();
        }

        class Book : IPrintable
        {
            public string Name { get; set; }
            public string Author { get; set; }
            public void PrintInfo()
            {
                Console.WriteLine($"Book: {Name} by {Author}");
            }
        }

        class Magazine : IPrintable
        {
            public string Name { get; set; }
            public int IssueNum { get; set; }
            public void PrintInfo()
            {
                Console.WriteLine($"Magazine: {Name}, Issue: {IssueNum}");
            }
        }
        
        // для задания 5
        static async Task<int> GetDataAsync()
        {
            await Task.Delay(2000);
            return 2;
        }

        // для задания 6
        interface IPerson
        {
            string Name { get; }
            int Age { get; }
            string GetDescription();
        }

        class Student : IPerson
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Group { get; set; }

            public string GetDescription()
            {
                return $"student: {Name}, age: {Age}, group: {Group}";
            }
        }

        class Teacher : IPerson
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Department { get; set; }

            public string GetDescription()
            {
                return $"teacher: {Name}, department: {Department}";
            }
        }

        static async Task<List<Student>> LoadStudentAsync()
        {
            await Task.Delay(1000);
            return new List<Student>
            {
                new Student {Name = "alex", Age = 19, Group = "CS"},
                new Student {Name = "masha", Age = 21, Group = "math"},
                new Student {Name = "jonh", Age = 18, Group = "physics"}
            };
        }
    }
}

