// namespace IBT.Domain.Entities
// {

//     public class TimeSlot : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public TimeOnly StartTime { get; set; }
//         public TimeOnly EndTime { get; set; }
//         public int Order { get; set; }

//         public Guid StageId { get; set; }
//         public Stage Stage { get; set; } = null!;

//         public ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();
//     }
// }