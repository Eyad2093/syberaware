// using IBT.Domain.Entities;
// using IBT.Domain.Enums;

// namespace IBT.Domain.Entites
// {

//     public class PurchaseRequestApproval : BaseEntity
//     {
//         public Guid PurchaseRequestId { get; set; }
//         public PurchaseRequest? PurchaseRequest { get; set; }

//         public Guid ApproverId { get; set; }
//         public User? Approver { get; set; }

//         public ApprovalLevel ApprovalLevel { get; set; }
//         public ApprovalDecision Decision { get; set; }
//         public string? Comments { get; set; }
//         public DateTime? DecisionDate { get; set; }

//         public Guid? DelegatedFromId { get; set; }
//         public User? DelegatedFrom { get; set; }
//         public string? DelegationReason { get; set; }

//         public int ApprovalOrder { get; set; }
//         public bool IsCurrentlApprover { get; set; }
//         public DateTime? EscalationDate { get; set; }


//         public void Approve(string? comments = null)
//         {
//             Decision = ApprovalDecision.Approved;
//             Comments = comments;
//             DecisionDate = DateTime.UtcNow;
//             IsCurrentlApprover = false;
//         }

//         public void Reject(string? comments = null)
//         {
//             Decision = ApprovalDecision.Rejected;
//             Comments = comments;
//             DecisionDate = DateTime.UtcNow;
//             IsCurrentlApprover = false;
//         }

//         public bool IsOverdue() => EscalationDate.HasValue && DateTime.UtcNow > EscalationDate.Value;

//     }
// }