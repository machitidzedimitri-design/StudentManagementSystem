using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StudentManagementSystem.Models;

namespace StudentManagementSystem.Extensions
{
    public static class StudentExtensions
    {
        public static string GetFullName(this Student student)
        {
            return $"{student.FirstName} {student.LastName}";
        }
    }
}
