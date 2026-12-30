// namespace IBT.Domain.Entities
// {

//     public class EvalMethod : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }
//         public int Order { get; set; }
//         public DateTime? DueDate { get; set; }
//         public decimal MaxPoints { get; set; } = 100;

//         public Guid CourseOfferingMinorWeightId { get; set; }
//         public CourseOfferingMinorWeight CourseOfferingMinorWeight { get; set; } = null!;

//         public ICollection<EvalQuestion> EvalQuestions { get; set; } = new List<EvalQuestion>();
//     }
// }