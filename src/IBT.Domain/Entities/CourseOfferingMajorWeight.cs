// namespace IBT.Domain.Entities
// {

//     public class CourseOfferingMajorWeight : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public string? Description { get; set; }
//         public decimal Percentage { get; set; }
//         public int Order { get; set; }

//         public Guid CourseOfferingId { get; set; }
//         public CourseOffering CourseOffering { get; set; } = null!;

//         public ICollection<CourseOfferingMinorWeight> CourseOfferingMinorWeights { get; set; } = new List<CourseOfferingMinorWeight>();
//     }
// }