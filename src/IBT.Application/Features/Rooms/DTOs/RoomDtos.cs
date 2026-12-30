using IBT.Domain.Enums;

namespace IBT.Application.Features.Rooms.DTOs
{

    public record RoomDto(
        Guid Id,
        string Number,
        string? Name,
        string? Building,
        int Floor,
        int Capacity,
        RoomEquipment Equipment,
        string? Description);

    public record CreateRoomDto(
        string Number,
        string? Name,
        string? Building,
        int Floor,
        int Capacity,
        RoomEquipment Equipment,
        string? Description);

    public record UpdateRoomDto(
        string? Number,
        string? Name,
        string? Building,
        int? Floor,
        int? Capacity,
        RoomEquipment? Equipment,
        string? Description);
}