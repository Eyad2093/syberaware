using System.Security.Claims;
using IBT.Application.Common.Interfaces;
using IBT.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace IBT.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    private string Claim(string type) => User?.FindFirst(type)?.Value ?? string.Empty;

    public Guid UserId => Guid.TryParse(Claim(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
    public string Email => Claim(ClaimTypes.Email);
    public string FirstName => Claim("firstName");
    public string LastName => Claim("lastName");
    public string FullName => $"{FirstName} {LastName}".Trim();

    public UserRole Roles => int.TryParse(Claim("roles"), out var roles) ? (UserRole)roles : UserRole.None;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
    public bool IsActive => bool.TryParse(Claim("isActive"), out var active) && active;

    public string? IpAddress => _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
    public string? UserAgent => _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();

    public bool IsSysAdmin => Roles.HasFlag(UserRole.SysAdmin);
    public bool IsHR => Roles.HasFlag(UserRole.HR);
    public bool IsSchoolHead => Roles.HasFlag(UserRole.SchoolHead);
    public bool IsStageHead => Roles.HasFlag(UserRole.StageHead);
    public bool IsTeacher => Roles.HasFlag(UserRole.Teacher);
    public bool IsStudent => Roles.HasFlag(UserRole.Student);
    public bool IsParent => Roles.HasFlag(UserRole.Parent);
    public bool IsFinance => Roles.HasFlag(UserRole.Finance);

    // Impersonation is declared in the interface but not built anywhere in the template.
    public bool IsImpersonating => false;
    public Guid? RealUserId => null;
}
