using Domain.Common;

namespace Domain.Models;

public class Semester: BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    public virtual ICollection<Teaching> Teachings { get; set; } = new List<Teaching>();
}