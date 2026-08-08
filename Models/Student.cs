using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public Faculty Faculty { get; set; }
        public double AverageScore { get; set; }
        public List<Course> Courses { get; set; }

        public Student(int id, string firstName, string lastName, int age, Faculty faculty, double averageScore)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Faculty = faculty;
            AverageScore = averageScore;
            Courses = new List<Course>();
        }

        public Student()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Courses = new List<Course>();
        }

        public void AddCourse(Course course)
        {
            Courses.Add(course);
        }

        public override string ToString()
        {
            return $"[{Id}] {FirstName} {LastName}, Age: {Age}, Faculty: {Faculty}, Avg: {AverageScore:F2}, Courses: {Courses.Count}";
        }
    }
}
