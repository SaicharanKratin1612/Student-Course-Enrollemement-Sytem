using Domain.Entities;

namespace Domain.Interfaces;

public interface IEnrollmentRepository
{
    void Add(Enrollment enrollment);
    bool Exists(int studentId, int courseId);
    IEnumerable<Enrollment> GetAll();
}
