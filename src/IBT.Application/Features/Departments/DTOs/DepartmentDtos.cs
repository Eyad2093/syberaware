using IBT.Application.Features.Users.DTOs;

namespace IBT.Application.Features.Departments.DTOs
{

    public record DepartmentDto(
        Guid Id,
        string Name,
        string? Description,
        UserBriefDto? Head,
        int MemberCount,
        int CourseCount);
}