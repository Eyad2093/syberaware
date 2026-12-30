// namespace IBT.Domain.Entities
// {

//     public class PurchaseRequestAttachment : BaseEntity
//     {
//         public Guid PurchaseRequestId { get; set; }
//         public PurchaseRequest? PurchaseRequest { get; set; }

//         public string FileName { get; set; } = string.Empty;
//         public string FileType { get; set; } = string.Empty;
//         public long FileSize { get; set; }
//         public string FilePath { get; set; } = string.Empty;
//         public string? Description { get; set; }

//         public Guid UploadedById { get; set; }
//         public User? UploadedBy { get; set; }
//         public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

//         public bool IsQuote { get; set; }
//         public bool IsSpecification { get; set; }
//     }
// }