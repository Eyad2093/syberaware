// namespace IBT.Domain.Entities
// {

//     public class EvalQuestionAnswer : BaseEntity
//     {
//         public Guid StudentId { get; set; }
//         public User Student { get; set; } = null!;

//         public Guid EvalQuestionId { get; set; }
//         public EvalQuestion EvalQuestion { get; set; } = null!;

//         public decimal PointsEarned { get; set; }
//         public DateTime? GradedAt { get; set; }
//         public Guid? GradedById { get; set; }
//         public User? GradedBy { get; set; }
//         public string? Remarks { get; set; }
//         public string? TeacherFeedback { get; set; }
//     }
// }