using TestProject.Domain.Roles;

namespace TestProject.Domain.Users;

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string UserName { get; set; }

    public required string PasswordHash { get; set; }

    public ICollection<Role> Roles { get; set; } = new List<Role>();

    public bool HasRole(string roleName)
    {
        return Roles.Any(role => role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
    }
}
