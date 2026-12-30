// namespace IBT.Domain.Entities
// {
//     public class Stage : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }

//         //Leadership
//         public Guid? HeadId { get; set; }
//         public User? Head { get; set; }

//         public Guid? IBCoordinatorId { get; set; }
//         public User? IBCoordinator { get; set; }

//         //navigation properties
//         public ICollection<Grade> Grades { get; set; } = new List<Grade>();
//         public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
//         public ICollection<User> AdminCoordinators { get; set; } = new List<User>();
//     }
// }