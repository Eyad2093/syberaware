namespace IBT.Application.Features.Courses.DTOs;

public record CourseDto(
    Guid Id,
    string Name,
    string? Description,
    string? Code,
    int Credits,
    Guid GradeId,
    string GradeName,
    Guid DepartmentId,
    string DepartmentName);

public record CreateCourseDto(
    string Name,
    string? Description,
    string? Code,
    int Credits,
    Guid GradeId,
    Guid DepartmentId);

public record UpdateCourseDto(
    string? Name,
    string? Description,
    string? Code,
    int? Credits);
