namespace Domain.Entities;

public class Enrollment
{
    public int StudentId { get; }
    public int CourseId { get; }
    public DateTime EnrollmentDate { get; }
    public string Grade { get; }

    public Enrollment(int studentId, int courseId)
    {
        StudentId = studentId;
        CourseId = courseId;
        EnrollmentDate = DateTime.Now;
    }

    // Method Overloading
    public Enrollment(int studentId, int courseId, string grade)
        : this(studentId, courseId)
    {
        Grade = grade;
    }
}
