using IBT.Domain.Enums;

namespace IBT.Application.Common.Interfaces
{

    public interface ICurrentUserService
    {
        Guid UserId { get; }
        string Email { get; }
        string FirstName { get; }
        string LastName { get; }
        string FullName { get; }
        UserRole Roles { get; }
        bool IsAuthenticated { get; }
        bool IsActive { get; }
        string? IpAddress { get; }
        string? UserAgent { get; }

        bool IsSysAdmin { get; }
        bool IsHR { get; }
        bool IsSchoolHead { get; }
        bool IsStageHead { get; }
        bool IsTeacher { get; }
        bool IsStudent { get; }
        bool IsParent { get; }
        bool IsFinance { get; }

        bool IsImpersonating { get; }

        Guid? RealUserId { get; }
    }
}
