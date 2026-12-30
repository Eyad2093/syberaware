namespace IBT.Application.Features.Users.DTOs
{

    public record UserDto(
        Guid Id,
        string Email,
        string FirstName,
        string LastName,
        string FullName,
        bool IsActive,
        string Roles,
        DateTime CreatedAt,
        DateTime? UpdatedAt);

    public record CreateUserDto(
        string Email,
        string FirstName,
        string LastName,
        bool IsActive,
        string Roles);

    public record UpdateUserDto(
        string? FirstName,
        string? LastName,
        bool? IsActive,
        string? Roles);

    public record UserBriefDto(
        Guid Id,
        string FullName,
        string Email);
}