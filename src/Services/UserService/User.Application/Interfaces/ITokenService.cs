using UserEntity = User.Domain.Entities.User;

namespace User.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(UserEntity user);
}
