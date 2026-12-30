using IBT.Domain.Entities;

namespace IBT.Application.Common.Interfaces
{

    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        string GenerateMagicLinkToken(string email, Guid userId);
        (bool IsValid, string? Email, Guid? UserId) ValidateMagicLinkToken(string token);
        (bool IsValid, Guid? UserId) ValidateAccessToken(string token);
    }
}
