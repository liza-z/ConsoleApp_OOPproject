using ConsoleApp_OOPproject.Models;
using ConsoleApp_OOPproject.Services;

while (true)
{
    Console.WriteLine("\n=== Menu ===");
    Console.WriteLine("1. Add student");
    Console.WriteLine("2. View all student");
    Console.WriteLine("3. Search student by roll number");
    Console.WriteLine("4. Update student's grade");
    Console.WriteLine("5. Exit");
    Console.Write("Choose:");
    string choice = Console.ReadLine() ?? string.Empty;

    switch (choice)
    {
        case "1":
            StudentServices.AddStudent();
            break;
        case "2":
            StudentServices.ViewAllStudents();
            break;
        case "3":
            StudentServices.SearchStudentByRollNumber();
            break;
        case "4":
            StudentServices.UpdateStudentGrade();
            break;
        case "5":
            return;
        default:
            Console.WriteLine("Please, enter valid key.");
            break;
    }
}

