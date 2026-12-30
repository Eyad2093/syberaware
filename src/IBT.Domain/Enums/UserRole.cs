namespace IBT.Domain.Enums
{
    [Flags]
    public enum UserRole
    {
        None = 0,
        SysAdmin = 1,
        User = 2,
        Employee = 4,
        Teacher = 8,
        Student = 16,
        Parent = 32,
        HR = 64,
        SchoolHead = 128,
        StageHead = 256,
        IBCoordinator = 512,
        AdmissionStudentAffairs = 1024,
        Finance = 2048,
        QualityCouncil = 4096,
        CommunityPlatformModerator = 8192,
        Procurement = 16384,
        BudgetController = 32768,
    }
}