using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly List<Course> _courses = new();

    public void Add(Course course) => _courses.Add(course);

    public Course GetById(int id) =>
        _courses.FirstOrDefault(c => c.Id == id);

    public IEnumerable<Course> GetAll() => _courses;
}
