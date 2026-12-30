using IBT.Domain.Enums;

namespace IBT.Application.Features.Seasons.DTOs;

public record SeasonDto(
    Guid Id,
    string Name,
    int Year,
    SeasonType SeasonType,
    int GlobalSequence,
    DateTime StartDate,
    DateTime EndDate,
    int CourseOfferingCount);

public record CreateSeasonDto(
    string Name,
    int Year,
    SeasonType SeasonType,
    int GlobalSequence,
    DateTime StartDate,
    DateTime EndDate);

public record UpdateSeasonDto(
    string? Name,
    int? Year,
    SeasonType? SeasonType,
    DateTime? StartDate,
    DateTime? EndDate);
