using Casandra_Task.Data;
using Casandra_Task.Models;
using Casandra_Task.Services;

CassandraDbContext? context = null;

try
{
    // 1. Initialize Database Context
    context = new CassandraDbContext();

    // 2. Initialize Services
    var studentService = new StudentService(context);

    // 3. Display Method
    void PrintStudents(string title)
    {
        Console.WriteLine("\n========== " + title + " ==========");

        var students = studentService.GetAllStudents(
            "CS",
            "Fall"
        );

        foreach (var student in students)
        {
            Console.WriteLine(
                $"ID: {student.StudentId}, " +
                $"Name: {student.Name}, " +
                $"Age: {student.Age}, " +
                $"Grade: {student.Grade}"
            );
        }
    }

    // 4. Clear Old Data (Testing Only)
    context.Session.Execute("TRUNCATE Students");

    Console.WriteLine("Database Cleared!");

    PrintStudents("INITIAL DATA");

    // 5. Create Students
    var students = new List<Student>
    {
        new Student
        {
            Department = "CS",
            Semester = "Fall",
            StudentId = 1,
            Name = "Ali",
            Age = 20,
            Grade = 85
        },

        new Student
        {
            Department = "CS",
            Semester = "Fall",
            StudentId = 2,
            Name = "Ahmed",
            Age = 21,
            Grade = 90
        },

        new Student
        {
            Department = "CS",
            Semester = "Fall",
            StudentId = 3,
            Name = "Omar",
            Age = 22,
            Grade = 75
        },

        new Student
        {
            Department = "CS",
            Semester = "Fall",
            StudentId = 4,
            Name = "Mona",
            Age = 19,
            Grade = 95
        },

        new Student
        {
            Department = "CS",
            Semester = "Fall",
            StudentId = 5,
            Name = "Sara",
            Age = 20,
            Grade = 88
        }
    };

    studentService.AddStudents(students);

    PrintStudents("AFTER INSERTING 5 STUDENTS");

    // 6. Update Student
    studentService.UpdateStudentAge(
        "CS",
        "Fall",
        2,
        23
    );

    PrintStudents("AFTER UPDATING STUDENT 2");

    // 7. Delete Student
    studentService.DeleteStudent(
        "CS",
        "Fall",
        5
    );

    PrintStudents("AFTER DELETING STUDENT 5");

    Console.WriteLine("\n========== PROGRAM FINISHED ==========");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    context?.Close();
}