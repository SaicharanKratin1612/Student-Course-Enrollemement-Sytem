namespace Domain.Entities;

public class Course
{
    public int Id { get; }
    public string Title { get; }

    public Course(int id, string title)
    {
        Id = id;
        Title = title;
    }
}
