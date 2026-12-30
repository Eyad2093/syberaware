// using IBT.Domain.Enums;


// namespace IBT.Domain.Entities
// {

//     public class StudentParent : BaseEntity
//     {
//         public Guid StudentId { get; set; }
//         public User Student { get; set; } = null!;

//         public Guid ParentId { get; set; }
//         public User Parent { get; set; } = null!;

//         public RelationshipType RelationshipType { get; set; }
//         public bool IsPrimaryContact { get; set; }
//         public bool IsEmergencyContact { get; set; } = true;
//         public bool CanPickupStudent { get; set; } = true;
//         public string? Notes { get; set; }
//     }
// }