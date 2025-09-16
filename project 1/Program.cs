using project_1.Data;
using project_1.Models;

namespace project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new StudentSystemContext();

            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter registration date ");
            DateTime registeredOn = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());

            var student = new Student
            {
                Name = studentName,
                RegisteredOn = registeredOn
            };
            context.Students.Add(student);
            context.SaveChanges();
            Console.WriteLine("Student saved.\n");

            Console.Write("Enter course name: ");
            string courseName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter course start date  ");
            DateTime startDate = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());

            Console.Write("Enter course end date  ");
            DateTime endDate = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());

            Console.Write("Enter course price: ");
            decimal price = decimal.Parse(Console.ReadLine() ?? "0");

            var course = new Course
            {
                Name = courseName,
                StartDate = startDate,
                EndDate = endDate,
                Price = price
            };
            context.Courses.Add(course);
            context.SaveChanges();
            Console.WriteLine("Course saved.\n");

            var studentCourse = new StudentCourse
            {
                StudentId = student.StudentId,
                CourseId = course.CourseId
            };
            context.StudentCourses.Add(studentCourse);
            context.SaveChanges();

            Console.WriteLine($"Student {student.Name} enrolled in course {course.Name}.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}