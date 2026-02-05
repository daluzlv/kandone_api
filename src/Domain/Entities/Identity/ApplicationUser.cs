using Microsoft.AspNetCore.Identity;
using Domain.Entities;

namespace Domain.Entities.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public ICollection<Project> Projects { get; private set; } = new List<Project>();
}
