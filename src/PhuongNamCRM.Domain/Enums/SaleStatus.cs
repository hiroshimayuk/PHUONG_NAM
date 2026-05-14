namespace PhuongNamCRM.Domain.Enums;

public enum SaleStatus
{
    Available = 0,
    Reserved = 1,
    Deposited = 2,
    Sold = 3,
    Locked = 4
}

public enum LeadStatus
{
    New = 0,
    Contacted = 1,
    Interested = 2,
    Negotiating = 3,
    Deposited = 4,
    ClosedWon = 5,
    ClosedLost = 6
}

public enum TransactionStatus
{
    Draft = 0,
    PendingApproval = 1,
    Approved = 2,
    Deposited = 3,
    Contracted = 4,
    Completed = 5,
    Cancelled = 6
}

public enum ActivityType
{
    Call = 0,
    Meeting = 1,
    Email = 2,
    SiteVisit = 3,
    FollowUp = 4,
    Note = 5
}

public enum CustomerPriority
{
    Hot = 1,
    Warm = 2,
    Cold = 3
}
