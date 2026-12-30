// namespace IBT.Domain.Entities
// {

//     public class FileUpload : BaseEntity
//     {
//         public string OriginalFileName { get; set; } = string.Empty;
//         public string SecureFileName { get; set; } = string.Empty;
//         public string FilePath { get; set; } = string.Empty;
//         public string ContentType { get; set; } = string.Empty;
//         public long SizeInBytes { get; set; }
//         public string FileHash { get; set; } = string.Empty;
//         public string Category { get; set; } = string.Empty;
//         public string? Description { get; set; }

//         public Guid UploadedByUserId { get; set; }
//         public User? UploadedBy { get; set; }

//         public string Status { get; set; } = "Uploaded";
//         public DateTime? ScannedAt { get; set; }
//         public string? ScanResult { get; set; }
//         public string? ScannerName { get; set; }
//         public bool IsQuarantined { get; set; }
//         public string? QuarantineReason { get; set; }
//     }
// }