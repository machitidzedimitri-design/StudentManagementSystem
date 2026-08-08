using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;
using StudentManagementSystem.Extensions;
using StudentManagementSystem.Exceptions;

var repository = new StudentRepository();

repository.Load();

bool running = true;

while (running)
{
    PrintMenu();
    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                AddStudent();
                break;
            case "2":
                UpdateStudent();
                break;
            case "3":
                DeleteStudent();
                break;
            case "4":
                SearchStudent();
                break;
            case "5":
                ShowAllStudents(repository.GetAllStudents());
                break;
            case "6":
                FilterStudents();
                break;
            case "7":
                SortStudents();
                break;
            case "8":
                repository.Save();
                break;
            case "9":
                repository.Load();
                break;
            case "0":
                running = false;
                repository.Save();
                Console.WriteLine("Goodbye!");
                break;
            default:
                Console.WriteLine("Invalid option, please try again.");
                break;
        }
    }
    catch (StudentNotFoundException ex)
    {
        Console.WriteLine($"Not found: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid input: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }
    finally
    {
        Console.WriteLine();
    }
}

void PrintMenu()
{
    Console.WriteLine("===== Student Management System =====");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. Update Student");
    Console.WriteLine("3. Delete Student");
    Console.WriteLine("4. Search Student");
    Console.WriteLine("5. Show All Students");
    Console.WriteLine("6. Filter Students");
    Console.WriteLine("7. Sort Students");
    Console.WriteLine("8. Save");
    Console.WriteLine("9. Load");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");
}

void AddStudent()
{
    Console.Write("Id: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("First name: ");
    string firstName = Console.ReadLine() ?? "";

    Console.Write("Last name: ");
    string lastName = Console.ReadLine() ?? "";

    Console.Write("Age: ");
    int age = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Faculty (IT, Business, Law, Medicine, Arts): ");
    Faculty faculty = Enum.Parse<Faculty>(Console.ReadLine() ?? "IT", ignoreCase: true);

    Console.Write("Average score: ");
    double avgScore = double.Parse(Console.ReadLine() ?? "0");

    var student = new Student(id, firstName, lastName, age, faculty, avgScore);
    repository.AddStudent(student);
}

void UpdateStudent()
{
    Console.Write("Id of student to update: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    repository.UpdateStudent(id, student =>
    {
        Console.Write($"New first name (leave blank to keep '{student.FirstName}'): ");
        string firstName = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(firstName))
            student.FirstName = firstName;

        Console.Write($"New average score (leave blank to keep '{student.AverageScore}'): ");
        string scoreInput = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(scoreInput))
            student.AverageScore = double.Parse(scoreInput);
    });

    Console.WriteLine("Student updated successfully.");
}

void DeleteStudent()
{
    Console.Write("Id of student to delete: ");
    int id = int.Parse(Console.ReadLine() ?? "0");
    repository.DeleteStudent(id);
    Console.WriteLine("Student deleted successfully.");
}

void SearchStudent()
{
    Console.Write("Enter name (or part of it) to search: ");
    string namePart = Console.ReadLine() ?? "";
    var results = repository.Search(namePart);
    ShowAllStudents(results);
}

void ShowAllStudents(List<Student> students)
{
    if (!students.Any())
    {
        Console.WriteLine("No students to show.");
        return;
    }

    foreach (Student s in students)
    {
        Console.WriteLine($"{s} | Full name: {s.GetFullName()}");
    }
}

void FilterStudents()
{
    Console.WriteLine("Filter by: 1) Faculty=IT  2) AverageScore > 90  3) Adults (18+)  4) Group by faculty");
    string? option = Console.ReadLine();

    switch (option)
    {
        case "1":
            ShowAllStudents(repository.FilterByFaculty(Faculty.IT));
            break;
        case "2":
            ShowAllStudents(repository.FilterAboveScore(90));
            break;
        case "3":
            ShowAllStudents(repository.FilterAdults());
            break;
        case "4":
            var groups = repository.GroupByFaculty();
            foreach (var group in groups)
            {
                Console.WriteLine($"--- {group.Key} ---");
                ShowAllStudents(group.Value);
            }
            break;
        default:
            Console.WriteLine("Invalid filter option.");
            break;
    }
}

void SortStudents()
{
    Console.WriteLine("Sort by: 1) Age (ascending)  2) Average score (descending)");
    string? option = Console.ReadLine();

    switch (option)
    {
        case "1":
            ShowAllStudents(repository.SortByAge());
            break;
        case "2":
            ShowAllStudents(repository.SortByAverageScoreDescending());
            break;
        default:
            Console.WriteLine("Invalid sort option.");
            break;
    }
}
