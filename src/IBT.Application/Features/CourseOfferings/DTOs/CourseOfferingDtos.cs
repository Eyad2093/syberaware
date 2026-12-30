namespace IBT.Application.Features.CourseOfferings.DTOs;

public record CourseOfferingDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    string? CourseCode,
    Guid SeasonId,
    string SeasonName,
    int ClassCount);

public record CreateCourseOfferingDto(
    Guid CourseId,
    Guid SeasonId);
