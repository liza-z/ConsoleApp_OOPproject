using ConsoleApp_OOPproject.Models;
using System.Xml.Serialization;

namespace ConsoleApp_OOPproject.Services
{
    static class StudentServices
    {
        public static void AddStudent()
        {
            List<Student> students = ReadFromFile();

            Console.WriteLine("--- Add New Student ---");
            string name = EnterName();
            int rollNumber = EnterRollNumber(students);
            char grade = EnterGrade();

            Student newStudent = new Student
            {
                Name = name,
                RollNumber = rollNumber,
                Grade = grade.ToString()
            };

            students.Add(newStudent);
            Console.WriteLine($"Student has been added successfully. New student: {newStudent}");

            UpdateFile(students);
        }

        private static int EnterRollNumber(List<Student> students)
        {
            int rollNumber;
            while (true)
            {
                Console.Write("Enter Roll Number: ");
                if (!int.TryParse(Console.ReadLine(), out rollNumber))
                {
                    Console.WriteLine("Please enter valid number.");
                    continue;
                }

                if (students.Any(s => s.RollNumber == rollNumber))
                {
                    Console.WriteLine("This roll number already exists.");
                }
                else break;
            }

            return rollNumber;
        }

        private static char EnterGrade()
        {
            char grade;
            while (true)
            {
                Console.Write("Enter Grade (A-F): ");
                string gradeInput = Console.ReadLine()?.ToUpper() ?? string.Empty;

                grade = gradeInput[0];
                break;
            }

            return grade;
        }

        private static string EnterName()
        {
            string name;
            while (true)
            {
                Console.Write("Enter name: ");
                name = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Name is required.");
                    continue;
                }
                break;
            }

            return name;
        }

        public static void SearchStudentByRollNumber()
        {
            List<Student> students = ReadFromFile();
            Console.Write("Enter Roll Number: ");
            if (!int.TryParse(Console.ReadLine(), out int rollNumber))
            {
                Console.WriteLine("Incorrect Number.");
                return;
            }

            var student = students.FirstOrDefault(s => s.RollNumber == rollNumber);

            if (student != null)
            {
                Console.WriteLine(student);
            }
            else
            {
                Console.WriteLine("Student wasn't found.");
            }
        }


        public static void ViewAllStudents()
        {
            List<Student> students = ReadFromFile();
            Console.WriteLine("=== All Students ===");

            if (students.Count == 0)
            {
                Console.WriteLine("Students list is empty");
                return;
            }

            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }


        public static void UpdateStudentGrade()
        {
            List<Student> students = ReadFromFile();
            Console.Write("Enter Roll Number: ");
            if (!int.TryParse(Console.ReadLine(), out int rollNumber))
            {
                Console.WriteLine("Incorrecr Number.");
                return;
            }

            var student = students.FirstOrDefault(s => s.RollNumber == rollNumber);

            if (student != null)
            {
                Console.WriteLine($"Student: {student.Name}, Current Grade: {student.Grade}");

                char newGrade;
                while (true)
                {
                    Console.Write("Enter New Grade (A-F): ");
                    string gradeInput = Console.ReadLine()?.ToUpper() ?? string.Empty;

                    newGrade = gradeInput[0];
                    break;
                }

                student.Grade = newGrade.ToString();
                Console.WriteLine($"Grade was updeted successfully! Updated info: {student}");
            }
            else
            {
                Console.WriteLine("Student wasn't found.");
            }

            UpdateFile(students);
        }

        /// <summary>
        /// Create file
        /// </summary>
        private static List<Student> ReadFromFile()
        {
            string path = GetFilePath();

            if (!File.Exists(path))
            {
                List<Student> emptyList = new List<Student>();
                UpdateFile(emptyList);
                return emptyList; 
            }

            using (StreamReader reader = new StreamReader(path))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
                return (List<Student>)serializer.Deserialize(reader);
            }
        }

        private static string GetFilePath()
        {
            string currentDirectory = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName ?? string.Empty;
            string dataFolderName = "data";
            string dataFolderPath = Path.Combine(currentDirectory, dataFolderName);

            string fileName = "StudentsList.xml";
            return Path.Combine(dataFolderPath, fileName);
        }

        private static void UpdateFile(List<Student> students)
        {
            string path = GetFilePath();

            using (StreamWriter writer = new StreamWriter(path))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
                serializer.Serialize(writer, students);
            }
        }
    }
}
