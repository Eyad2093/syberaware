// using IBT.Domain.Entites;
// using IBT.Domain.Enums;

// namespace IBT.Domain.Entities
// {

//     public class ApprovalEscalation : BaseEntity
//     {
//         public Guid PurchaseRequestApprovalId { get; set; }
//         public PurchaseRequestApproval? PurchaseRequestApproval { get; set; }

//         public Guid OriginalApproverId { get; set; }
//         public User? OriginalApprover { get; set; }

//         public Guid EscalatedToUserId { get; set; }
//         public User? EscalatedToUser { get; set; }

//         public ApprovalLevel FromLevel { get; set; }
//         public ApprovalLevel ToLevel { get; set; }
//         public DateTime EscalationDate { get; set; }
//         public string Reason { get; set; } = string.Empty;
//         public bool IsAutomatic { get; set; }
//         public DateTime? ResolvedAt { get; set; }
//         public string? Resolution { get; set; }
//     }
// }
