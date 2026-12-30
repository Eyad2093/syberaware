using IBT.Domain.Enums;
namespace IBT.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public bool IsActive { get; set; } = true;

        //Authentication
        public string? MagicLinkToken { get; set; }
        public DateTime? MagicLinkTokenExpiry { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        //lecacy integration
        public string? EemUserId { get; set; }
        public string? EemUserCode { get; set; }

        //roles
        public UserRole _Roles = UserRole.User;
        public UserRole Roles
        {
            get => _Roles;
            set => _Roles = value | UserRole.User;
        }

        //Role convinience properties
        public bool IsSysAdmin => Roles.HasFlag(UserRole.SysAdmin);
        public bool IsHR => Roles.HasFlag(UserRole.HR);
        public bool IsSchoolHead => Roles.HasFlag(UserRole.SchoolHead);
        public bool IsStageHead => Roles.HasFlag(UserRole.StageHead);
        public bool IsIBCoordinator => Roles.HasFlag(UserRole.IBCoordinator);
        public bool IsTeacher => Roles.HasFlag(UserRole.Teacher);
        public bool IsStudent => Roles.HasFlag(UserRole.Student);
        public bool IsParent => Roles.HasFlag(UserRole.Parent);
        public bool IsEmployee => Roles.HasFlag(UserRole.Employee);
        public bool IsFinance => Roles.HasFlag(UserRole.Finance);

        //navigation properties
        //         public ICollection<Stage> HeadOfStages { get; set; } = new List<Stage>();
        //         public ICollection<Stage> IBCoordinatorOfStages { get; set; } = new List<Stage>();
        //         public ICollection<Stage> AdminCoordinatorOfStages { get; set; } = new List<Stage>();
        //         public ICollection<Department> HeadOfDepartments { get; set; } = new List<Department>();
        //         public ICollection<Department> MemberOfDepartments { get; set; } = new List<Department>();

        //         public ICollection<EvalQuestionAnswer> StudentAnswers { get; set; } = new List<EvalQuestionAnswer>();
        //         public ICollection<EvalQuestionAnswer> GradedAnswers { get; set; } = new List<EvalQuestionAnswer>();


        //         public ICollection<StudentParent> ChildOf { get; set; } = new List<StudentParent>();
        //         public ICollection<StudentParent> ParentOf { get; set; } = new List<StudentParent>();
    }
}