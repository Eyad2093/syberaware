namespace IBT.Domain.Enums;

public enum ApprovalLevel
{
    DepartmentHead = 1,
    StageHead = 2,
    SchoolHead = 3,
    Finance = 4,
    BudgetController = 5,
    SysAdmin = 6,
    External = 7
}

public enum ApprovalDecision
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    RequestMoreInfo = 3,
    Delegated = 4
}