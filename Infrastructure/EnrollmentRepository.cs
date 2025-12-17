using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly List<Enrollment> _enrollments = new();

    public void Add(Enrollment enrollment) => _enrollments.Add(enrollment);

    public bool Exists(int studentId, int courseId) =>
        _enrollments.Any(e =>
            e.StudentId == studentId && e.CourseId == courseId);

    public IEnumerable<Enrollment> GetAll() => _enrollments;
}
