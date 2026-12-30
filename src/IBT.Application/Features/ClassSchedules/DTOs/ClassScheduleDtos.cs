namespace IBT.Application.Features.ClassSchedules.DTOs
{

    public record ClassScheduleDto(
        Guid Id,
        Guid ClassId,
        string ClassName,
        Guid RoomId,
        string RoomNumber,
        Guid TimeSlotId,
        string TimeSlotName,
        TimeOnly StartTime,
        TimeOnly EndTime,
        IBT.Domain.Enums.DayOfWeek DayOfWeek);

    public record CreateClassScheduleDto(
        Guid ClassId,
        Guid RoomId,
        Guid TimeSlotId,
        IBT.Domain.Enums.DayOfWeek DayOfWeek);
}