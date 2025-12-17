using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();

    public void Add(Student student) => _students.Add(student);

    public Student GetById(int id) =>
        _students.FirstOrDefault(s => s.Id == id);

    public IEnumerable<Student> GetAll() => _students;
}
