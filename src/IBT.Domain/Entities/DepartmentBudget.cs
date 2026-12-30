// namespace IBT.Domain.Entities
// {

//     public class DepartmentBudget : BaseEntity
//     {
//         public Guid DepartmentId { get; set; }
//         public Department? Department { get; set; }

//         public string FiscalYear { get; set; } = string.Empty;
//         public string? BudgetCategory { get; set; }
//         public decimal AllocatedAmount { get; set; }
//         public decimal SpentAmount { get; set; }
//         public decimal CommittedAmount { get; set; }
//         public decimal RemainingAmount => AllocatedAmount - SpentAmount - CommittedAmount;

//         public DateTime StartDate { get; set; }
//         public DateTime EndDate { get; set; }
//         public bool IsActive { get; set; }
//         public string? Notes { get; set; }

//         public ICollection<BudgetAdjustment> Adjustments { get; set; } = new List<BudgetAdjustment>();
//     }
// }