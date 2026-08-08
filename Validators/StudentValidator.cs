using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StudentManagementSystem.Models;

namespace StudentManagementSystem.Validators
{
    public static class StudentValidator
    {
        public static void Validate(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FirstName))
                throw new ArgumentException("First name cannot be empty.");

            if (string.IsNullOrWhiteSpace(student.LastName))
                throw new ArgumentException("Last name cannot be empty.");

            if (student.Age <= 0 || student.Age > 120)
                throw new ArgumentException("Age must be a realistic positive number.");

            if (student.AverageScore < 0 || student.AverageScore > 100)
                throw new ArgumentException("Average score must be between 0 and 100.");
        }
    }
}
