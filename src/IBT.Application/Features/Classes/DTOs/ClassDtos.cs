using IBT.Application.Features.Users.DTOs;

namespace IBT.Application.Features.Classes.DTOs;

public record ClassDto(
    Guid Id,
    string Name,
    string? Description,
    int MaxStudents,
    Guid CourseOfferingId,
    string CourseName,
    string SeasonName,
    List<UserBriefDto> Teachers,
    int StudentCount);

public record CreateClassDto(
    string Name,
    string? Description,
    int MaxStudents,
    Guid CourseOfferingId);

public record UpdateClassDto(
    string? Name,
    string? Description,
    int? MaxStudents);

