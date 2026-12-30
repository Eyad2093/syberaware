// using IBT.Domain.Enums;

// namespace IBT.Domain.Entities
// {

//     public class Season : BaseEntity
//     {
//         public string Name { get; set; } = string.Empty;
//         public int Year { get; set; }
//         public SeasonType SeasonType { get; set; }
//         public int GlobalSequence { get; set; }
//         public DateTime StartDate { get; set; }
//         public DateTime EndDate { get; set; }

//         public ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();
//     }
// }