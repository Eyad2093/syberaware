using System.Runtime.CompilerServices;

namespace IBT.Application.Features.Auth.DTOs
{
    public record MagicLinkRequestDto(string Email);
    public record VerifyMagicLinkDto(string Token);
    public record RefreshTokenDto(string RefreshToken);
    public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, string TokenType = "Bearer");
    public record CurrentUserDto(Guid Id, string Email, string FirstName, string LastName, String FullName, string Roles, bool IsActive);
}