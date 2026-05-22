using User.Application.DTOs;
using User.Application.Interfaces;
using UserEntity = User.Domain.Entities.User;

namespace User.Application.Services;

public class UserAppService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public UserAppService(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _users.GetByEmailAsync(request.Email, ct) is not null)
            throw new InvalidOperationException("Email already registered.");

        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user, ct);
        return new AuthResponse(_tokens.GenerateToken(user), user.Id, user.Email);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        return new AuthResponse(_tokens.GenerateToken(user), user.Id, user.Email);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserProfileDto(user.Id, user.Email, user.FullName, user.CreatedAt);
    }
}
