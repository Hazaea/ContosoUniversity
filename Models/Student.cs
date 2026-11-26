using System.ComponentModel.DataAnnotations;

namespace ContosoUniversity.Models;

public class Student
{
    public int ID { get; set; }

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstMidName { get; set; } = string.Empty;

    [Display(Name = "Enrollment Date")]
    [DataType(DataType.Date)]
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;

    public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
}
