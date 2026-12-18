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
            while (isRunning)// Loops the menú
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

                // Runs the selected menu option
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

        // Gets all students and lets the user choose how to sort them
        public static void GetStudents(GymnasiumDBContext context)
        {
            Console.WriteLine("Hur vill du sortera studenterna?\n" +
                "Förnamn(1) eller efternamn(2)");

            // Stores whether to sort by first name or last name
            int sortOptionOne = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionOne))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            Console.WriteLine("stigande(1) eller fallande(2) årdning?");

            // Stores whether the sort order should be ascending or descending
            int sortOptionTwo = 0;
            while (!int.TryParse(Console.ReadLine(), out sortOptionTwo))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            // if statment that sorts the students bassed on the user sort choise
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

        // Gets students from a selected class and sorts them
        public static void GetStudentsInClass(GymnasiumDBContext context)
        {
            Console.WriteLine("Vilken Class vill du hämta studenter från?");

            // Shows all classes and their IDs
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

            // Selects the query based on the chosen sorting options using a switch expression with a tuple
            List<Student> studentList = (sortOptionOne, sortOptionTwo) switch
            {
                (1,1) => context.Students.OrderBy(s => s.FirstName).Where(s => s.ClassId == sClass).ToList(),
                (1,2) => context.Students.OrderByDescending(s => s.FirstName).Where(s => s.ClassId == sClass).ToList(),
                (2,1) => context.Students.OrderBy(s => s.LastName).Where(s => s.ClassId == sClass).ToList(),
                (2,2) => context.Students.OrderByDescending(s => s.LastName).Where(s => s.ClassId == sClass).ToList(),
                _ => context.Students.Where(s => s.ClassId == sClass).ToList()
            };

            // Prints each student in the selected class
            studentList.ForEach(s => Console.WriteLine($"{s.FirstName} {s.LastName}"));

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        // Creates a new student from the user's input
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

            // Creates a student object with the entered information
            var newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonalNumber = personalNumber,
                ClassId = classId
            };

            // Adds the new student to the database context
            context.Students.Add(newStudent);

            // Saves the changes to the database
            context.SaveChanges();
            Console.WriteLine("Succsesfully added a student");

            Console.WriteLine("Tryck enter för att gå tillbaka");
            Console.ReadLine();
        }

        // Gets staff members, optionally filtered by role, and sorts them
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

        // Creates a new staff member from the user's input
        public static void AddStaff(GymnasiumDBContext context)
        {
            Console.WriteLine("Ange personalens förnamn:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Ange personalens efternamn:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Ange role ID:");

            // Shows all roles and their IDs
            context.Roles.ToList().ForEach(r => Console.WriteLine($"{r.Id} {r.Name}"));

            int roleId = 0;
            while (!int.TryParse(Console.ReadLine(), out roleId))
            {
                Console.WriteLine("ange ett giltigt tal");
            }

            // Creates a staff object with the entered information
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