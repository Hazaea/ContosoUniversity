namespace ContosoUniversity.Models;

public class HomeIndexViewModel
{
    public int StudentCount { get; set; }

    public int CourseCount { get; set; }

    public int EnrollmentCount { get; set; }

    public IReadOnlyList<Student> RecentStudents { get; set; } = Array.Empty<Student>();
}
