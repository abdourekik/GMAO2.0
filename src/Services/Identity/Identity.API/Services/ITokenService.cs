using Identity.Domain.Entities;

namespace Identity.API.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}