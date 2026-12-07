using System;
using System.Collections.Generic;
using System.Text;

namespace Casandra_Task.Models
{
    internal class Student
    {
        public string Department { get; set; } = "";

        public string Semester { get; set; } = "";

        public int StudentId { get; set; }

        public string Name { get; set; } = "";

        public int Age { get; set; }

        public double Grade { get; set; }
    }
}