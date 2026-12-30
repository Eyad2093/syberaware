// namespace IBT.Domain.Entities
// {
//     public class Grade : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }

//         //Navigation properties
//         public Guid? StageID { get; set; }
//         public Stage Stage { get; set; } = null!;

//         public ICollection<Course> Courses { get; set; } = new List<Course>();

//     }
// }