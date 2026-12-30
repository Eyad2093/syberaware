// namespace IBT.Domain.Entities
// {

//     public class Course : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; } = null;
//         public string Code { get; set; }
//         public int Credits { get; set; }

//         public Guid GradeId { get; set; }
//         public Grade Grade { get; set; } = null!;

//         public Guid DepartmentId { get; set; }
//         public Department Department { get; set; } = null!;

//         public ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();
//     }
// }