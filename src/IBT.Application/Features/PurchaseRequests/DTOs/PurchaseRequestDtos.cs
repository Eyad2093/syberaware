using IBT.Domain.Enums;

namespace IBT.Application.Features.PurchaseRequests.DTOs
{

    public record PurchaseRequestDto(
        Guid Id,
        string RequestNumber,
        Guid RequesterId,
        string RequesterName,
        Guid DepartmentId,
        string DepartmentName,
        decimal TotalAmount,
        string Currency,
        PurchaseRequestStatus Status,
        PurchaseRequestPriority Priority,
        DateTime RequiredByDate,
        string Justification,
        string? VendorName,
        string? VendorContact,
        string? BudgetCategory,
        string? RejectionReason,
        DateTime? SubmittedAt,
        DateTime? ApprovedAt,
        DateTime? CompletedAt,
        DateTime CreatedAt,
        List<PurchaseRequestItemDto> Items,
        List<PurchaseRequestApprovalDto> Approvals,
        bool CanEdit,
        bool CanCancel,
        bool CanApprove);

    public record PurchaseRequestItemDto(
        Guid Id,
        string Description,
        string? Specifications,
        int Quantity,
        string Unit,
        decimal UnitPrice,
        decimal TotalPrice,
        string? ItemCode,
        string? Category,
        string? Notes);

    public record PurchaseRequestApprovalDto(
        Guid Id,
        Guid ApproverId,
        string ApproverName,
        ApprovalLevel ApprovalLevel,
        ApprovalDecision Decision,
        string? Comments,
        DateTime? DecisionDate,
        bool IsCurrentApprover,
        bool IsOverdue);

    public record CreatePurchaseRequestDto(
        Guid DepartmentId,
        string Currency,
        PurchaseRequestPriority Priority,
        DateTime RequiredByDate,
        string Justification,
        string? VendorName,
        string? VendorContact,
        string? BudgetCategory,
        List<CreatePurchaseRequestItemDto> Items);

    public record CreatePurchaseRequestItemDto(
        string Description,
        string? Specifications,
        int Quantity,
        string Unit,
        decimal UnitPrice,
        string? ItemCode,
        string? Category,
        string? Notes);

    public record ProcessApprovalDto(
        ApprovalDecision Decision,
        string? Comments);

    public record PurchaseRequestFilterDto(
        PurchaseRequestStatus? Status,
        PurchaseRequestPriority? Priority,
        Guid? RequesterId,
        Guid? DepartmentId,
        decimal? MinAmount,
        decimal? MaxAmount,
        DateTime? StartDate,
        DateTime? EndDate,
        string? SearchTerm,
        int PageNumber = 1,
        int PageSize = 20);
}