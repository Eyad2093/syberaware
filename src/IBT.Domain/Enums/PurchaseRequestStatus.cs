namespace IBT.Domain.Enums;

public enum PurchaseRequestStatus
{
    Draft = 0,
    Submitted = 1,
    UnderReview = 2,
    PartiallyApproved = 3,
    Approved = 4,
    Rejected = 5,
    Cancelled = 6,
    Completed = 7,
    OnHold = 8
}