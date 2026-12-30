namespace IBT.Application.Features.TimeSlots.DTOs
{

    public record TimeSlotDto(
        Guid Id,
        string Name,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int Order,
        Guid StageId,
        string StageName);

    public record CreateTimeSlotDto(
        string Name,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int Order,
        Guid StageId);
}