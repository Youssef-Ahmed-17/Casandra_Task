using Cassandra;
using Casandra_Task.Data;
using Casandra_Task.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Casandra_Task.Services
{
    internal class StudentService
    {
        private readonly ISession _session;

        public StudentService(CassandraDbContext context)
        {
            _session = context.Session;
        }

        // CREATE
        public void AddStudents(List<Student> students)
        {
            foreach (var student in students)
            {
                var query = new SimpleStatement(
                    @"INSERT INTO Students
                    (department, semester, student_id, name, age, grade)
                    VALUES (?, ?, ?, ?, ?, ?)",

                    student.Department,
                    student.Semester,
                    student.StudentId,
                    student.Name,
                    student.Age,
                    student.Grade
                );

                _session.Execute(query);
            }
        }

        // READ
        public List<Student> GetAllStudents(
            string department,
            string semester)
        {
            var query = new SimpleStatement(
                @"SELECT * FROM Students
                  WHERE department = ?
                  AND semester = ?",
                department,
                semester
            );

            var result = _session.Execute(query);

            var students = new List<Student>();

            foreach (var row in result)
            {
                students.Add(new Student
                {
                    Department = row.GetValue<string>("department"),
                    Semester = row.GetValue<string>("semester"),
                    StudentId = row.GetValue<int>("student_id"),
                    Name = row.GetValue<string>("name"),
                    Age = row.GetValue<int>("age"),
                    Grade = row.GetValue<double>("grade")
                });
            }

            return students;
        }

        // UPDATE
        public void UpdateStudentAge(
            string department,
            string semester,
            int id,
            int newAge)
        {
            var query = new SimpleStatement(
                @"UPDATE Students
                  SET age = ?
                  WHERE department = ?
                  AND semester = ?
                  AND student_id = ?",

                newAge,
                department,
                semester,
                id
            );

            _session.Execute(query);
        }

        // DELETE
        public void DeleteStudent(
            string department,
            string semester,
            int id)
        {
            var query = new SimpleStatement(
                @"DELETE FROM Students
                  WHERE department = ?
                  AND semester = ?
                  AND student_id = ?",

                department,
                semester,
                id
            );

            _session.Execute(query);
        }
    }
}

