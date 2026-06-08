using Microsoft.EntityFrameworkCore;
using TestProject.Application.Abstractions;
using TestProject.Domain.Users;

namespace TestProject.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Include(user => user.Roles)
            .SingleOrDefaultAsync(user => user.UserName == userName, cancellationToken);
    }

    public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Include(user => user.Roles)
            .SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
