// namespace IBT.Domain.Entities
// {

//     public class EvalQuestion : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }
//         public int Order { get; set; }
//         public decimal MaxPoints { get; set; }

//         public Guid EvalMethodId { get; set; }
//         public EvalMethod EvalMethod { get; set; } = null!;

//         public ICollection<EvalQuestionAnswer> EvalQuestionAnswers { get; set; } = new List<EvalQuestionAnswer>();
//     }
// }