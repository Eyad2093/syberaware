using IBT.Domain.Enums;

namespace IBT.Application.Features.StudentParents.DTOs
{

    public record StudentParentDto(
        Guid Id,
        Guid StudentId,
        string StudentName,
        Guid ParentId,
        string ParentName,
        string ParentEmail,
        RelationshipType RelationshipType,
        bool IsPrimaryContact,
        bool IsEmergencyContact,
        bool CanPickupStudent,
        string? Notes);

    public record CreateStudentParentDto(
        Guid StudentId,
        Guid ParentId,
        RelationshipType RelationshipType,
        bool IsPrimaryContact,
        bool IsEmergencyContact,
        bool CanPickupStudent,
        string? Notes);

    public record StudentParentSummaryDto(
        Guid StudentId,
        string StudentName,
        List<ParentSummaryDto> Parents,
        ParentSummaryDto? PrimaryContact,
        int TotalParents);

    public record ParentSummaryDto(
        Guid ParentId,
        string ParentName,
        string ParentEmail,
        RelationshipType RelationshipType,
        bool IsPrimaryContact,
        bool IsEmergencyContact,
        bool CanPickupStudent);
}