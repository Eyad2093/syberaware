// namespace IBT.Domain.Entities
// {

//     public class Class : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }
//         public int MaxStudents { get; set; }

//         public Guid CourseOfferingId { get; set; }
//         public CourseOffering CourseOffering { get; set; } = null!;

//         public ICollection<User> Teachers { get; set; } = new List<User>();
//         public ICollection<User> Students { get; set; } = new List<User>();
//         public ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();
//     }
// }