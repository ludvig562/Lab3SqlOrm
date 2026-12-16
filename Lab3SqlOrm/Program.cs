using Lab3SqlOrm.Data;
using Lab3SqlOrm.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Identity.Client;
using System.Threading.Channels;

namespace Lab3SqlOrm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GymnasiumDBContext context = new GymnasiumDBContext();

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("Vad vill du göra?\n" +
                    "(1) Hämta alla elever\n" +
                    "(2) Hämta alla elever i en klass\n" +
                    "(3) Lägga till en student\n" +
                    "(4) Hämta alla anstälda\n" +
                    "(5) Lägga till en anstäld\n" +
                    "(0) Avsluta");

                int menuchoice = 0;
                while (!int.TryParse(Console.ReadLine(), out menuchoice))
                {
                    Console.WriteLine("ange ett giltigt tal");
                }

                switch (menuchoice)
                {
                    case 1:
                        GetStudents(context);
                        break;
                    case 2:
                        GetStudentsInClass(context);
                        break;
                    case 3:
                        AddStudents(context);
                        break;
                    case 4:
                        GetStaff(context);
                        break;
                    case 5:
                        AddStaff(context);
                        break;
                    default:
                        isRunning = false;
                        break;
                }

                Console.Clear();
            }

        }

        public static void GetStudents(GymnasiumDBContext context)
        {
            Console.WriteLine("Hur vill du sortera studenterna?\n" +
                "Förnamn(1) eller efternamn(2)");

            int sortOptionOne = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionOne))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            Console.WriteLine("stigande(1) eller fallande(2) årdning?");

            int sortOptionTwo = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionTwo))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            if (sortOptionOne == 1)
            {
                if (sortOptionTwo == 1)
                {
                    context.Students.OrderBy(s => s.FirstName).ToList().ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
                }
                else
                {
                    context.Students.OrderByDescending(s => s.FirstName).ToList().ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
                }
            }
            else
            {
                if (sortOptionTwo == 1)
                {
                    context.Students.OrderBy(s => s.LastName).ToList().ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
                }
                else
                {
                    context.Students.OrderByDescending(s => s.LastName).ToList().ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
                }
            }

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        public static void GetStudentsInClass(GymnasiumDBContext context)
        {
            Console.WriteLine("Vilken Class vill du hämta studenter från?");

            context.SchoolClasses.ToList().ForEach(s => Console.WriteLine($"{s.Id} {s.Name}"));

            Console.WriteLine("Ange klass Id");

            int sClass = 0;
            while (!int.TryParse(Console.ReadLine(), out sClass))
            {
                Console.WriteLine("ange ett giltigt tal");
            }


            Console.WriteLine("Hur vill du sortera studenterna?\n" +
                "Förnamn(1) eller efternamn(2)");

            int sortOptionOne = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionOne))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            Console.WriteLine("stigande(1) eller fallande(2) årdning?");

            int sortOptionTwo = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionTwo))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            List<Student> studentList = (sortOptionOne, sortOptionTwo) switch
            {
                (1,1) => context.Students.OrderBy(s => s.FirstName).Where(s => s.ClassId == sClass).ToList(),
                (1,2) => context.Students.OrderByDescending(s => s.FirstName).Where(s => s.ClassId == sClass).ToList(),
                (2,1) => context.Students.OrderBy(s => s.LastName).Where(s => s.ClassId == sClass).ToList(),
                (2,2) => context.Students.OrderByDescending(s => s.LastName).Where(s => s.ClassId == sClass).ToList(),
                _ => context.Students.Where(s => s.ClassId == sClass).ToList()
            };

            studentList.ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        public static void AddStudents(GymnasiumDBContext context)
        {
            Console.WriteLine("Ange elevens förnamn:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Ange elevens efternamn:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Ange personnummer:");
            string personalNumber = Console.ReadLine();

            Console.WriteLine("Ange klassens ID:");
            int classId = 0;
            while (!int.TryParse(Console.ReadLine(), out classId))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            var newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonalNumber = personalNumber,
                ClassId = classId
            };

            context.Students.Add(newStudent);

            context.SaveChanges();

            Console.WriteLine("Succsesfully added a student");

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        public static void GetStaff(GymnasiumDBContext context)
        {
            Console.WriteLine("Vilka anstälda vill du se?\n" +
                "Ange Id (0 för att visa alla)");

            context.Roles.ToList().ForEach(r => Console.WriteLine($"{r.Id} {r.Name}"));

            int staffChoise = 0;
            while (!int.TryParse(Console.ReadLine(), out staffChoise))
            {
                Console.WriteLine("ange ett giltigt tal");
            }


            Console.WriteLine("Hur vill du sortera de anstälda?\n" +
                "Förnamn(1) eller efternamn(2)");

            int sortOptionOne = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionOne))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            Console.WriteLine("stigande(1) eller fallande(2) årdning?");

            int sortOptionTwo = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionTwo))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            if(staffChoise == 0)
            {
                context.Staff.ToList().ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
            }
            else
            {
                List<Staff> stafftList = (sortOptionOne, sortOptionTwo) switch
                {
                    (1, 1) => context.Staff.OrderBy(s => s.FirstName).Where(s => s.RoleId == staffChoise).ToList(),
                    (1, 2) => context.Staff.OrderByDescending(s => s.FirstName).Where(s => s.RoleId == staffChoise).ToList(),
                    (2, 1) => context.Staff.OrderBy(s => s.LastName).Where(s => s.RoleId == staffChoise).ToList(),
                    (2, 2) => context.Staff.OrderByDescending(s => s.LastName).Where(s => s.RoleId == staffChoise).ToList(),
                    _ => context.Staff.Where(s => s.RoleId == staffChoise).ToList()
                };

                stafftList.ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));
            }

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        public static void AddStaff(GymnasiumDBContext context)
        {
            Console.WriteLine("Ange personalens förnamn:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Ange personalens efternamn:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Ange role ID:");

            context.Roles.ToList().ForEach(r => Console.WriteLine($"{r.Id} {r.Name}"));

            int roleId = 0;
            while (!int.TryParse(Console.ReadLine(), out roleId))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            var newStaff = new Staff()
            {
                FirstName = firstName,
                LastName = lastName,
                RoleId = roleId
            };

            context.Staff.Add(newStaff);

            context.SaveChanges();
            Console.WriteLine("Succsesfully added a staff menmber");


            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }
    }
}