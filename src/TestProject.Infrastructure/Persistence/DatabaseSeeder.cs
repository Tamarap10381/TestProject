using Microsoft.EntityFrameworkCore;
using TestProject.Application.Abstractions;
using TestProject.Domain.Roles;
using TestProject.Domain.Users;

namespace TestProject.Infrastructure.Persistence;

public sealed class DatabaseSeeder(AppDbContext dbContext, IPasswordHasher passwordHasher) : IDatabaseSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        var operatorRole = await EnsureRoleAsync(RoleNames.Operator, cancellationToken);
        var controllerRole = await EnsureRoleAsync(RoleNames.Controller, cancellationToken);

        await EnsureUserAsync("operator", "ChangeMe123!", operatorRole, cancellationToken);
        await EnsureUserAsync("controller", "ChangeMe123!", controllerRole, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Role> EnsureRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        var role = await dbContext.Roles.SingleOrDefaultAsync(role => role.Name == roleName, cancellationToken);

        if (role is not null)
        {
            return role;
        }

        role = new Role { Name = roleName };
        dbContext.Roles.Add(role);

        return role;
    }

    private async Task EnsureUserAsync(
        string userName,
        string password,
        Role role,
        CancellationToken cancellationToken)
    {
        var userExists = await dbContext.Users.AnyAsync(user => user.UserName == userName, cancellationToken);

        if (userExists)
        {
            return;
        }

        dbContext.Users.Add(new User
        {
            UserName = userName,
            PasswordHash = passwordHasher.Hash(password),
            Roles = new List<Role> { role }
        });
    }
}
