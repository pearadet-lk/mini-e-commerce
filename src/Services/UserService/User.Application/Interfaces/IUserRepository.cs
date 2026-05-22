using UserEntity = User.Domain.Entities.User;

namespace User.Application.Interfaces;

public interface IUserRepository
{
    Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserEntity?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<UserEntity> AddAsync(UserEntity user, CancellationToken ct = default);
}
