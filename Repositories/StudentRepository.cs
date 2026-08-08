using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Models;
using StudentManagementSystem.Validators;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudentManagementSystem.Repositories
{
    public delegate void StudentAddedHandler(Student student);

    public class StudentRepository
    {
        private readonly List<Student> _students = new();
        private readonly Dictionary<int, Student> _studentsById = new();

        private const string FilePath = "students.json";

        public StudentAddedHandler? OnStudentAdded;

        public StudentRepository()
        {
            OnStudentAdded = delegate (Student student)
            {
                Console.WriteLine("Student Added Successfully");
            };
        }

        public void AddStudent(Student student)
        {
            StudentValidator.Validate(student);

            if (_studentsById.ContainsKey(student.Id))
                throw new ArgumentException($"A student with Id {student.Id} already exists.");

            _students.Add(student);
            _studentsById[student.Id] = student;

            OnStudentAdded?.Invoke(student);
        }

        public void UpdateStudent(int id, Action<Student> updateAction)
        {
            Student student = GetStudent(id);
            updateAction(student);
            StudentValidator.Validate(student);
        }

        public void DeleteStudent(int id)
        {
            Student student = GetStudent(id);
            _students.Remove(student);
            _studentsById.Remove(id);
        }

        public Student GetStudent(int id)
        {
            if (_studentsById.TryGetValue(id, out Student? student))
                return student;

            throw new StudentNotFoundException($"Student with Id {id} was not found.");
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public List<Student> Search(string namePart)
        {
            return _students
                .Where(s => s.FirstName.Contains(namePart, StringComparison.OrdinalIgnoreCase)
                         || s.LastName.Contains(namePart, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Student> SortByAge()
        {
            return _students.OrderBy(s => s.Age).ToList();
        }

        public List<Student> SortByAverageScoreDescending()
        {
            return _students.OrderByDescending(s => s.AverageScore).ToList();
        }

        public List<Student> FilterByFaculty(Faculty faculty)
        {
            return _students.Where(s => s.Faculty == faculty).ToList();
        }

        public List<Student> FilterAboveScore(double minScore)
        {
            return _students.Where(s => s.AverageScore > minScore).ToList();
        }

        public List<Student> FilterAdults()
        {
            return _students.Where(s => s.Age >= 18).ToList();
        }

        public double GetAverageScoreOverall()
        {
            if (!_students.Any())
                return 0;

            return _students.Average(s => s.AverageScore);
        }

        public Student? GetTopStudent()
        {
            if (!_students.Any())
                return null;

            return _students.OrderByDescending(s => s.AverageScore).First();
        }

        public Dictionary<Faculty, List<Student>> GroupByFaculty()
        {
            return _students
                .GroupBy(s => s.Faculty)
                .ToDictionary(group => group.Key, group => group.ToList());
        }

        public void Save()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };

                using FileStream fileStream = new FileStream(FilePath, FileMode.Create, FileAccess.Write);
                JsonSerializer.Serialize(fileStream, _students, options);

                Console.WriteLine($"Saved {_students.Count} students to {FilePath}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while saving: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Save operation finished.");
            }
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    Console.WriteLine($"{FilePath} does not exist yet. Starting with an empty list.");
                    return;
                }

                using FileStream fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read);
                List<Student>? loaded = JsonSerializer.Deserialize<List<Student>>(fileStream);

                if (loaded == null)
                    throw new InvalidOperationException("File content could not be parsed.");

                _students.Clear();
                _studentsById.Clear();

                foreach (Student s in loaded)
                {
                    _students.Add(s);
                    _studentsById[s.Id] = s;
                }

                Console.WriteLine($"Loaded {_students.Count} students from {FilePath}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while loading: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Load operation finished.");
            }
        }
    }
}