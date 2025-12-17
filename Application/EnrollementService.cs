using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories;

namespace Application.Services;

public class EnrollmentService
{
    private readonly IStudentRepository _studentRepo;
    private readonly ICourseRepository _courseRepo;
    private readonly IEnrollmentRepository _enrollmentRepo;

    public EnrollmentService(
        IStudentRepository studentRepo,
        ICourseRepository courseRepo,
        IEnrollmentRepository enrollmentRepo)
    {
        _studentRepo = studentRepo;
        _courseRepo = courseRepo;
        _enrollmentRepo = enrollmentRepo;
    }

    public void AddStudent(int id, string name)
    {
        _studentRepo.Add(new Student(id, name));
    }

    public void AddCourse(int id, string title)
    {
        _courseRepo.Add(new Course(id, title));
    }

    // Constraint enforced here
    public bool EnrollStudent(int studentId, int courseId)
    {
        if (_enrollmentRepo.Exists(studentId, courseId))
            return false;

        _enrollmentRepo.Add(new Enrollment(studentId, courseId));
        return true;
    }

    // LINQ Operations
    public IEnumerable<object> GetEnrollments()
    {
        var enrollments = _enrollmentRepo.GetAll();
        var students = _studentRepo.GetAll();
        var courses = _courseRepo.GetAll();

        return enrollments
            .Join(students, e => e.StudentId, s => s.Id,
                (e, s) => new { e, s })
            .Join(courses, es => es.e.CourseId, c => c.Id,
                (es, c) => new
                {
                    Student = es.s.Name,
                    Course = c.Title,
                    es.e.EnrollmentDate
                })
            .OrderBy(x => x.Student);
    }

    public IEnumerable<object> GroupByCourse()
    {
        return _enrollmentRepo.GetAll()
            .GroupBy(e => e.CourseId)
            .Select(g => new
            {
                CourseId = g.Key,
                Count = g.Count()
            });
    }
}
