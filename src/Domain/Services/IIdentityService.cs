using Domain.Entities.Identity;

namespace Domain.Services;

public interface IIdentityService
{
    Task<IdentityResultDto> RegisterAsync(string email, string password, string userName);
    Task<IdentityResultDto> LoginAsync(string email, string password);
    Task<ApplicationUser?> GetUserByIdAsync(Guid userId);
    string? UserId { get; }
    bool IsAuthenticated { get; }
}

public record IdentityResultDto(bool Success, string Token, IEnumerable<string> Errors);
