// namespace IBT.Domain.Entities
// {

//     public class Department : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }

//         //Leadership
//         public Guid? HeadId { get; set; }
//         public User? Head { get; set; }

//         //navigation properties
//         public ICollection<User> Members { get; set; } = new List<User>();
//         public ICollection<Course> Courses { get; set; } = new List<Course>();
//     }
// }
