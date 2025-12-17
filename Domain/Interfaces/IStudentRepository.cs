using Domain.Entities;

namespace Domain.Interfaces;

public interface IStudentRepository
{
    void Add(Student student);
    Student GetById(int id);
    IEnumerable<Student> GetAll();
}
