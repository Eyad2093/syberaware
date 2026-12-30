// namespace IBT.Domain.Entities
// {

//     public class CourseOfferingMinorWeight : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }
//         public decimal Percentage { get; set; }
//         public int Order { get; set; }
//         public int ChooseBest { get; set; }

//         public Guid CourseOfferingMajorWeightId { get; set; }
//         public CourseOfferingMajorWeight CourseOfferingMajorWeight { get; set; } = null!;

//         public ICollection<EvalMethod> EvalMethods { get; set; } = new List<EvalMethod>();
//     }
// }