using Domain.Common;

namespace Domain.Models;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    
    public virtual ICollection<Teaching> Teachings { get; set; } = new List<Teaching>();
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}