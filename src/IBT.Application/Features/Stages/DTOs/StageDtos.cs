using IBT.Application.Features.Users.DTOs;

namespace IBT.Application.Features.Stages.DTOs;

public record StageDto(
    Guid Id,
    string Name,
    string? Description,
    UserBriefDto? Head,
    UserBriefDto? IBCoordinator,
    int GradeCount);
