namespace IBT.Domain.Enums;

[Flags]
public enum RoomEquipment
{
    None = 0,
    projector = 1,
    SmartBoard = 2,
    Computer = 4,
    WiFi = 8,
    AirConditioning = 16,
    Microphone = 32,
    SoundSystem = 64,
    Whiteboard = 128,
    Laboratory = 256,
    Gymnasium = 512,
}