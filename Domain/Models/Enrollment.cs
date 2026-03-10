using Domain.Common;

namespace Domain.Models;

public class Enrollment : BaseEntity
{
    public string EnrolledAt { get; set; } = string.Empty;
    
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    public Guid CourseId { get; set; }
    public virtual Course Course { get; set; } = null!;
}