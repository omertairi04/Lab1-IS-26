using Microsoft.AspNetCore.Identity;

namespace Domain.Models;

public class CoursesApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
}