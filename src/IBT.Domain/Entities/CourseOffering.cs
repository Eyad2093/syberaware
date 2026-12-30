// namespace IBT.Domain.Entities
// {

//     public class CourseOffering : BaseEntity
//     {
//         public Guid CourseId { get; set; }
//         public Course Course { get; set; } = null!;

//         public Guid SeasonId { get; set; }
//         public Season Season { get; set; } = null!;

//         public ICollection<Class> Classes { get; set; } = new List<Class>();
//         public ICollection<CourseOfferingMajorWeight> CourseOfferingMajorWeights { get; set; } = new List<CourseOfferingMajorWeight>();
//     }
// }