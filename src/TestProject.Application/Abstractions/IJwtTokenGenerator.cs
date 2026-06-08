using TestProject.Domain.Users;

namespace TestProject.Application.Abstractions;

public interface IJwtTokenGenerator
{
    JwtToken CreateToken(User user);
}
