// using IBT.Domain.Entities;

// namespace IBT.Domain.Entites
// {

//     public class PurchaseRequestItem : BaseEntity
//     {
//         public Guid PurchaseRequestId { get; set; }
//         public PurchaseRequest? PurchaseRequest { get; set; }

//         public string Description { get; set; } = string.Empty;

//         public string? Specification { get; set; }
//         public int Quantity { get; set; }
//         public string Unit { get; set; } = "Each";
//         public decimal UnitPrice { get; set; }
//         public decimal TotalPrice => Quantity * UnitPrice;
//         public string? ItemCode { get; set; }
//         public string? Category { get; set; }
//         public string? Notes { get; set; }
//     }
// }