namespace IBT.Application.Features.Grades.DTOs;

public record GradeDto(
    Guid Id,
    string Name,
    string? Description,
    Guid StageId,
    string StageName,
    int CourseCount);
