namespace IBT.Application.Features.FileUploads.DTOs
{

    public record FileUploadDto(
        Guid Id,
        string OriginalFileName,
        string ContentType,
        long SizeInBytes,
        string Category,
        string? Description,
        string Status,
        string? ScanResult,
        DateTime CreatedAt);

    public record FileUploadResultDto(
        bool Success,
        Guid? FileId,
        string? FileName,
        string? Error);
}