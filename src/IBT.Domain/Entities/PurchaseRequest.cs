// using IBT.Domain.Entites;
// using IBT.Domain.Enums;


// namespace IBT.Domain.Entities
// {

//     public class PurchaseRequest : BaseEntity
//     {
//         public string RequestNumber { get; set; } = string.Empty;

//         public Guid RequestId { get; set; }
//         public User? Requester { get; set; }

//         public Guid DepartmentID { get; set; }
//         public Department? Department { get; set; }

//         public decimal TotalAmount { get; set; }
//         public string Currency { get; set; } = "EGP";
//         public PurchaseRequestStatus Status { get; set; }
//         public PurchaseRequestPriority Priority { get; set; }

//         public DateTime RequiredByDate { get; set; }
//         public string Justification { get; set; } = string.Empty;
//         public string? VendorName { get; set; }
//         public string? VendorContact { get; set; }
//         public string? BudgetCategory { get; set; }
//         public decimal? BudgetRemaining { get; set; }
//         public string? RejectionReason { get; set; }

//         public DateTime? SubmittedAt { get; set; }
//         public DateTime? ApprovedAt { get; set; }
//         public DateTime? CompletedAt { get; set; }

//         public ICollection<PurchaseRequestItem> Items { get; set; } = new List<PurchaseRequestItem>();
//         public ICollection<PurchaseRequestApproval> Approvals { get; set; } = new List<PurchaseRequestApproval>();
//         public ICollection<PurchaseRequestAttachment> Attachments { get; set; } = new List<PurchaseRequestAttachment>();

//         public void Submit()
//         {
//             if (Status != PurchaseRequestStatus.Draft)
//                 throw new InvalidOperationException("Only draft requets can be submitted");
//             Status = PurchaseRequestStatus.Submitted;
//             SubmittedAt = DateTime.UtcNow;
//         }

//         public void Approve()
//         {
//             Status = PurchaseRequestStatus.Approved;
//             ApprovedAt = DateTime.UtcNow;
//         }

//         public void Reject(string Reason)
//         {
//             Status = PurchaseRequestStatus.Rejected;
//             RejectionReason = Reason;
//         }

//         public void Cancel()
//         {
//             if (Status == PurchaseRequestStatus.Completed)
//                 throw new InvalidOperationException("Completed requests cannot be cancelled");
//             Status = PurchaseRequestStatus.Cancelled;
//         }
//         public void Complete()
//         {
//             if (Status != PurchaseRequestStatus.Approved)
//                 throw new InvalidOperationException("Only approved requests can be completed");
//             Status = PurchaseRequestStatus.Completed;
//             CompletedAt = DateTime.UtcNow;
//         }

//         public void PlaceOnHold()
//         {
//             Status = PurchaseRequestStatus.OnHold;
//         }

//         public void CalculateTotalAmount()
//         {
//             TotalAmount = Items.Sum(i => i.Quantity * i.UnitPrice);
//         }

//     }
// }