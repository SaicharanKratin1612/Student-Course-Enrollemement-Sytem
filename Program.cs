using Application.Services;
using Infrastructure.Repositories;

class Program
{
    static void Main()
    {
        var service = new EnrollmentService(
            new StudentRepository(),
            new CourseRepository(),
            new EnrollmentRepository()
        );

        while (true)
        {
            Console.WriteLine("\n1. Add Student");
            Console.WriteLine("2. Add Course");
            Console.WriteLine("3. Enroll Student");
            Console.WriteLine("4. View Enrollments");
            Console.WriteLine("0. Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Id: ");
                    int sid = int.Parse(Console.ReadLine());
                    Console.Write("Name: ");
                    service.AddStudent(sid, Console.ReadLine());
                    break;

                case 2:
                    Console.Write("Id: ");
                    int cid = int.Parse(Console.ReadLine());
                    Console.Write("Title: ");
                    service.AddCourse(cid, Console.ReadLine());
                    break;

                case 3:
                    Console.Write("Student Id: ");
                    sid = int.Parse(Console.ReadLine());
                    Console.Write("Course Id: ");
                    cid = int.Parse(Console.ReadLine());
                    Console.WriteLine(
                        service.EnrollStudent(sid, cid)
                        ? "Enrolled"
                        : "Already Enrolled");
                    break;

                case 4:
                    foreach (var e in service.GetEnrollments())
                        Console.WriteLine(e);
                    break;

                case 0:
                    return;
            }
        }
    }
}
